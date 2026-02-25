using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ToolBox.Models.Enums;

namespace AuthApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet("guest")]
        [Authorize]
        public async Task<IActionResult> GetGuest() 
        {
            return Ok("Hello Guest");
        }

        [HttpGet("anonymous")]
        public async Task<IActionResult> GetAnonymous()
        {
            return Ok("Hello Anonymous");
        }

        [HttpGet("user")]
        [Authorize(Roles = Roles.User)]
        public async Task<IActionResult> GetUser()
        {
            return Ok("Hello User");
        }

        [HttpGet("admin")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> GetAdmin()
        {
            return Ok("Hello Admin");
        }
    }
}
