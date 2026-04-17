using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Todos.Models;
using Todos.ViewModel;
using Todos.Services;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity.Data;
using RefreshRequest = Microsoft.AspNetCore.Identity.Data.RefreshRequest;

namespace Todos.Controllers
{
    [Route("api/auth-v2")]
    [ApiController]
    public class AuthV2Controller : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _config;
        private readonly JwtTokenGenerator _tokenGenerator;


        public AuthV2Controller(UserManager<ApplicationUser> userManager, IConfiguration config, JwtTokenGenerator tokenGenerator)
        {
            _userManager = userManager;
            _config = config;
            _tokenGenerator = tokenGenerator;

        }

        // ================= REGISTER =================
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // التحقق من وجود المستخدم مسبقًا
            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
                return BadRequest(new { error = "Email already exists" });

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,

                // 🔥 حل مشكلة NULL
                FullName = model.FullName ?? "User"
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            await _userManager.AddToRoleAsync(user, "User");

            if (!result.Succeeded)
            {
                return BadRequest(new
                {
                    error = "Registration failed",
                    details = result.Errors.Select(e => e.Description)
                });
            }

            return Ok(new
            {
                message = "User registered successfully",
                userId = user.Id
            });
        }

        // ================= LOGIN =================
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginModel model)
        {
            // 1️⃣ Get user
            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
                return Unauthorized("Invalid credentials");

            // 2️⃣ Check password
            var isValid = await _userManager.CheckPasswordAsync(user, model.Password);

            if (!isValid)
                return Unauthorized("Invalid credentials");

            // 3️⃣ Generate tokens (🔥 مهم await)
            var accessToken = await _tokenGenerator.GenerateToken(user);

            var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

            // 4️⃣ Save refresh token
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

            await _userManager.UpdateAsync(user);

            // 5️⃣ Send cookie
            Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None, // 🔥 مهم جدًا
                Expires = DateTime.UtcNow.AddDays(7)
            });

            // 6️⃣ Return
            return Ok(new
            {
                token = accessToken
            });
        }
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken()
        {
            // 🍪 نأخذ refresh token من HttpOnly Cookie
            var refreshToken = Request.Cookies["refreshToken"];

            if (string.IsNullOrEmpty(refreshToken))
                return Unauthorized("No refresh token");

            var user = _userManager.Users
                .FirstOrDefault(x => x.RefreshToken == refreshToken);

            if (user == null || user.RefreshTokenExpiryTime < DateTime.UtcNow)
                return Unauthorized("Invalid or expired refresh token");

            // 🔥 Generate new Access Token
            var newAccessToken = _tokenGenerator.GenerateToken(user);

            // 🔄 ROTATION: Generate new Refresh Token
            var newRefreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

            await _userManager.UpdateAsync(user);

            // 🍪 Update cookie
            Response.Cookies.Append("refreshToken", newRefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = user.RefreshTokenExpiryTime
            });

            return Ok(new
            {
                accessToken = newAccessToken
            });
        }
        [HttpPost("logout-all")]
        public async Task<IActionResult> LogoutAll()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return NotFound();

            // 🔥 invalidate all tokens
            user.TokenVersion += 1;

            // optional: clear refresh token too
            user.RefreshToken = null;
            user.RefreshTokenExpiryTime = DateTime.UtcNow;

            await _userManager.UpdateAsync(user);

            return Ok("Logged out from all devices");
        }
        private string GenerateRefreshToken()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        }
        // ================= CHECK TOKEN =================
        [HttpGet("check-token")]
        public IActionResult CheckToken([FromQuery] string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return BadRequest(new { error = "Token required" });

            var handler = new JwtSecurityTokenHandler();

            if (!handler.CanReadToken(token))
                return BadRequest(new { error = "Invalid token" });

            var jwt = handler.ReadJwtToken(token);

            var userId = jwt.Claims
                .FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub)?.Value;

            var email = jwt.Claims
                .FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Email)?.Value;

            return Ok(new
            {
                isValid = true,
                userId,
                email,
                issuer = jwt.Issuer,
                audience = jwt.Audiences.FirstOrDefault(),
                validTo = jwt.ValidTo,
                isExpired = jwt.ValidTo < DateTime.UtcNow,
                claims = jwt.Claims.Select(c => new { c.Type, c.Value })
            });
        }
     
    }
}