using BLL.Models.Dtos;
using BLL.Models.Forms;
using BLL.Services;
using Microsoft.AspNetCore.Mvc;
using ToolBox.Models.Exceptions;

namespace AuthApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(AuthService authService) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<ActionResult<Guid>> Register([FromBody] RegisterForm form)
        {
            try
            {
                Guid newID = await authService.RegisterAsync(form);
                return Ok(newID);
            }
            catch(AuthException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<int>> Login([FromBody] LoginForm form)
        {
            try
            {
                LoginDTO? dto = await authService.LoginAsync(form);

                return dto is null ? BadRequest() : Ok(dto);
            }
            catch (AuthException ex)
            {
                return BadRequest(ex.Message);
            }

        }
    }
}
