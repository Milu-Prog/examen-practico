using BoticaOnlineAPI.Models;
namespace BoticaOnlineAPI.Repositories
{
    public interface IProductoRepositorio
    {
        Task<IEnumerable<Producto>> ObtenerTodosAsync(int pagina = 1, int tamanio = 10, string busqueda = null, string categoria = null);
        Task<Producto> ObtenerPorIdAsync(int id);
        Task<Producto> CrearAsync(Producto producto);
        Task ActualizarAsync(Producto producto);
        Task EliminarAsync(Producto producto);
        Task<IEnumerable<Producto>> ObtenerBajoStockAsync(int limite = 5);
    }
}
