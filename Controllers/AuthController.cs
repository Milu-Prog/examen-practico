using Microsoft.AspNetCore.Mvc;
using BoticaOnlineAPI.Services;
using BoticaOnlineAPI.DTOs;

namespace BoticaOnlineAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioServicio _servicio;
        public AuthController(IUsuarioServicio servicio) => _servicio = servicio;

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] LoginDto dto)
        {
            var user = await _servicio.RegisterAsync(dto.Username, dto.Password);
            return Created("", new { status = 201, data = new { user.Id, user.Username, user.Rol } });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var token = await _servicio.AuthenticateAsync(dto.Username, dto.Password);
            return Ok(new { status = 200, token });
        }
    }
}
