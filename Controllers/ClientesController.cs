using Microsoft.AspNetCore.Mvc;
using BoticaOnlineAPI.Services;
using BoticaOnlineAPI.DTOs;

namespace BoticaOnlineAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly IClienteServicio _servicio;
        public ClientesController(IClienteServicio servicio) => _servicio = servicio;

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var lista = await _servicio.ObtenerTodosAsync();
            return Ok(new { status = 200, data = lista });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var c = await _servicio.ObtenerPorIdAsync(id);
            if (c == null) return NotFound(new { status = 404, message = "Cliente no encontrado" });
            return Ok(new { status = 200, data = c });
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearClienteDto dto)
        {
            var creado = await _servicio.CrearAsync(dto);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, new { status = 201, data = creado });
        }
    }
}
