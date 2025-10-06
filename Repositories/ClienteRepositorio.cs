using BoticaOnlineAPI.Data;
using BoticaOnlineAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BoticaOnlineAPI.Repositories
{
    public class ClienteRepositorio : IClienteRepositorio
    {
        private readonly ApplicationDbContext _context;
        public ClienteRepositorio(ApplicationDbContext context) => _context = context;

        public async Task<IEnumerable<Cliente>> ObtenerTodosAsync() => await _context.Clientes.ToListAsync();
        public async Task<Cliente> ObtenerPorIdAsync(int id) => await _context.Clientes.FindAsync(id);
        public async Task<Cliente> CrearAsync(Cliente c) { _context.Clientes.Add(c); await _context.SaveChangesAsync(); return c; }
    }
}
