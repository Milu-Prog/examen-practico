using BoticaOnlineAPI.Data;
using BoticaOnlineAPI.Models;

namespace BoticaOnlineAPI.Repositories
{
    public class RecetaRepositorio : IRecetaRepositorio
    {
        private readonly ApplicationDbContext _context;
        public RecetaRepositorio(ApplicationDbContext context) => _context = context;

        public async Task<RecetaMedica> CrearAsync(RecetaMedica r) { _context.RecetasMedicas.Add(r); await _context.SaveChangesAsync(); return r; }
        public async Task<RecetaMedica> ObtenerPorIdAsync(int id) => await _context.RecetasMedicas.FindAsync(id);
    }
}
