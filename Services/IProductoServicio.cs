using BoticaOnlineAPI.DTOs;
namespace BoticaOnlineAPI.Services
{
    public interface IProductoServicio
    {
        Task<IEnumerable<ProductoDto>> ObtenerTodosAsync(int pagina, int tamanio, string busqueda, string categoria);
        Task<ProductoDto> ObtenerPorIdAsync(int id);
        Task<ProductoDto> CrearAsync(CrearProductoDto dto);
        Task ActualizarAsync(int id, CrearProductoDto dto);
        Task EliminarAsync(int id);
        Task<IEnumerable<ProductoDto>> ObtenerBajoStockAsync(int limite);
    }
}
