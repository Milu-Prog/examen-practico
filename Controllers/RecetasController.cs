using Microsoft.AspNetCore.Mvc;
using BoticaOnlineAPI.Services;

namespace BoticaOnlineAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class RecetasController : ControllerBase
    {
        private readonly IRecetaServicio _servicio;
        private readonly IWebHostEnvironment _env;
        public RecetasController(IRecetaServicio servicio, IWebHostEnvironment env) { _servicio = servicio; _env = env; }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromQuery] int clienteId)
        {
            var file = Request.Form.Files.FirstOrDefault();
            if (file == null) return BadRequest(new { status = 400, message = "Archivo obligatorio" });
            var uploads = Path.Combine(_env.ContentRootPath, "uploads");
            if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);
            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploads, fileName);
            using (var stream = System.IO.File.Create(filePath)) { await file.CopyToAsync(stream); }
            var created = await _servicio.SubirRecetaAsync(clienteId, filePath, fileName);
            return Created("", new { status = 201, data = created });
        }
    }
}
