using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Interfaces;
using UserManagement.Domain.Entities;

namespace UserManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AspNetUserController : ControllerBase
    {
        private readonly IAspNetUser _aspNetUserServuce;

        public AspNetUserController(IAspNetUser aspNetUserServuce)
        {
            _aspNetUserServuce = aspNetUserServuce;
        }

        [HttpGet("list")]
        public async Task<ActionResult<IEnumerable<AspNetUser>>> GetAll()
        {
            var users = await _aspNetUserServuce.GetAllAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AspNetUser>> GetUser(string id)
        {
            var user = await _aspNetUserServuce.GetByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> delete(string id)
        {
            await _aspNetUserServuce.Delete(id);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateUser([FromBody] AspNetUser user)
        {
            await _aspNetUserServuce.Update(user);
            return Ok();
        }

     
    }
}

