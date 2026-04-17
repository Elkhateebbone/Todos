using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using Todos.Models;

namespace Todos.Extension
{
    public static class WebApplicationBuilderExtension
    {
        public static WebApplicationBuilder AddAppAuthentication(this WebApplicationBuilder builder)
        {
            var secret = builder.Configuration.GetValue<string>("Jwt:Secret");
            var issuer = builder.Configuration.GetValue<string>("Jwt:Issuer");
            var audience = builder.Configuration.GetValue<string>("Jwt:Audience");
            var key = Encoding.ASCII.GetBytes(secret);

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),

                    ValidateIssuer = true,
                    ValidIssuer = issuer,

                    ValidateAudience = true,
                    ValidAudience = audience,

                    ValidateLifetime = true
                };

                // 🔥 HERE IS TOKEN VERSION CHECK
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        var userManager = context.HttpContext.RequestServices
                            .GetRequiredService<UserManager<ApplicationUser>>();

                        var userId = context.Principal.FindFirstValue(ClaimTypes.NameIdentifier);
                        var tokenVersionFromJwt = context.Principal.FindFirst("tv")?.Value;

                        if (string.IsNullOrEmpty(userId))
                        {
                            context.Fail("Invalid token");
                            return;
                        }

                        var user = await userManager.FindByIdAsync(userId);

                        if (user == null)
                        {
                            context.Fail("User not found");
                            return;
                        }

                        // 🔥 TOKEN VERSION VALIDATION (LOGOUT ALL DEVICES)
                        if (user.TokenVersion.ToString() != tokenVersionFromJwt)
                        {
                            context.Fail("Token revoked");
                            return;
                        }
                    }
                };
            });

            return builder;
        }
    }
}