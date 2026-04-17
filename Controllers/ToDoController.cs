using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Todos.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;

using Todos.Models;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Todos.Services;
using Todos.DTOs;

namespace Todos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TodoController : ControllerBase
    {
        private readonly IConfiguration _configuration; // Add this field
        private readonly TodoService _service;


        public TodoController(TodoService service) // Update constructor to accept IConfiguration
        {
            _service = service;
        }
        [HttpGet]
      public async Task<IActionResult> GetAll([FromQuery] TodoQueryParams param)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _service.GetPaged(userId, param);

            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                         ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var todo = await _service.GetByIdAsync(id);

            if (todo == null)
                return NotFound();

            return Ok(todo);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateTodoDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await _service.Create(dto, userId);
            return Ok();
        }

        // ================= UPDATE =================
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(UpdateTodoDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _service.Update(dto, userId);

            if (!result)
                return NotFound();

            return Ok();
        }
        [HttpDelete("{id}")]

        public async Task<IActionResult> Delete(int id)
        {

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Ok(await _service.Delete(id, userId));

        }
    
    }
     
}
