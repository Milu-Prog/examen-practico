using Microsoft.AspNetCore.Mvc;
using BoticaOnlineAPI.Services;
using BoticaOnlineAPI.DTOs;

namespace BoticaOnlineAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly IPedidoServicio _servicio;
        public PedidosController(IPedidoServicio servicio) => _servicio = servicio;

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearPedidoDto dto)
        {
            var creado = await _servicio.CrearPedidoAsync(dto);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, new { status = 201, data = creado });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var p = await _servicio.ObtenerPorIdAsync(id);
            if (p == null) return NotFound(new { status = 404, message = "Pedido no encontrado" });
            return Ok(new { status = 200, data = p });
        }
    }
}
