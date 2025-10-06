using Microsoft.AspNetCore.Mvc;
using BoticaOnlineAPI.Services;
using BoticaOnlineAPI.DTOs;

namespace BoticaOnlineAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoServicio _servicio;
        public ProductosController(IProductoServicio servicio) => _servicio = servicio;

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos([FromQuery] int pagina = 1, [FromQuery] int tamanio = 10, [FromQuery] string busqueda = null, [FromQuery] string categoria = null)
        {
            var lista = await _servicio.ObtenerTodosAsync(pagina, tamanio, busqueda, categoria);
            return Ok(new { status = 200, data = lista });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var p = await _servicio.ObtenerPorIdAsync(id);
            if (p == null) return NotFound(new { status = 404, message = "Producto no encontrado" });
            return Ok(new { status = 200, data = p });
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearProductoDto dto)
        {
            var creado = await _servicio.CrearAsync(dto);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, new { status = 201, data = creado });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] CrearProductoDto dto)
        {
            await _servicio.ActualizarAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            await _servicio.EliminarAsync(id);
            return NoContent();
        }

        [HttpGet("lowstock")]
        public async Task<IActionResult> BajoStock([FromQuery] int limite = 5)
        {
            var lista = await _servicio.ObtenerBajoStockAsync(limite);
            return Ok(new { status = 200, data = lista });
        }
    }
}
