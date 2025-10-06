using BoticaOnlineAPI.Models;
using BoticaOnlineAPI.Repositories;

namespace BoticaOnlineAPI.Services
{
    public class RecetaServicio : IRecetaServicio
    {
        private readonly IRecetaRepositorio _repo;
        public RecetaServicio(IRecetaRepositorio repo) { _repo = repo; }

        public async Task<RecetaMedica> SubirRecetaAsync(int clienteId, string ruta, string nombreArchivo)
        {
            var r = new RecetaMedica { ClienteId = clienteId, RutaArchivo = ruta, NombreArchivo = nombreArchivo };
            var created = await _repo.CrearAsync(r);
            return created;
        }

        public async Task<RecetaMedica> ObtenerPorIdAsync(int id) => await _repo.ObtenerPorIdAsync(id);
    }
}
