using Microsoft.EntityFrameworkCore;
using BoticaOnlineAPI.Data;
using BoticaOnlineAPI.Models;

namespace BoticaOnlineAPI.Repositories
{
    public class ProductoRepositorio : IProductoRepositorio
    {
        private readonly ApplicationDbContext _context;
        public ProductoRepositorio(ApplicationDbContext context) => _context = context;

        public async Task<IEnumerable<Producto>> ObtenerTodosAsync(int pagina = 1, int tamanio = 10, string busqueda = null, string categoria = null)
        {
            var query = _context.Productos.AsQueryable();
            if (!string.IsNullOrWhiteSpace(busqueda)) query = query.Where(p => p.Nombre.Contains(busqueda));
            if (!string.IsNullOrWhiteSpace(categoria)) query = query.Where(p => p.Categoria == categoria);
            return await query.Skip((pagina-1)*tamanio).Take(tamanio).ToListAsync();
        }

        public async Task<Producto> ObtenerPorIdAsync(int id) => await _context.Productos.FindAsync(id);

        public async Task<Producto> CrearAsync(Producto producto)
        {
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
            return producto;
        }

        public async Task ActualizarAsync(Producto producto)
        {
            _context.Productos.Update(producto);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(Producto producto)
        {
            producto.Eliminado = true;
            _context.Productos.Update(producto);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Producto>> ObtenerBajoStockAsync(int limite = 5) =>
            await _context.Productos.Where(p => p.Stock <= limite).ToListAsync();
    }
}
