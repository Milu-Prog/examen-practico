using BoticaOnlineAPI.Data;
using BoticaOnlineAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BoticaOnlineAPI.Repositories
{
    public class PedidoRepositorio : IPedidoRepositorio
    {
        private readonly ApplicationDbContext _context;
        public PedidoRepositorio(ApplicationDbContext context) => _context = context;

        public async Task<Pedido> CrearAsync(Pedido p)
        {
            _context.Pedidos.Add(p);
            await _context.SaveChangesAsync();
            return p;
        }

        public async Task<Pedido> ObtenerPorIdAsync(int id) =>
            await _context.Pedidos.Include(x => x.Detalles).ThenInclude(d => d.Producto).FirstOrDefaultAsync(x => x.Id == id);
    }
}
