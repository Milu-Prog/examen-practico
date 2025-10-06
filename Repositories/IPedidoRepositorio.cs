using BoticaOnlineAPI.Models;
namespace BoticaOnlineAPI.Repositories
{
    public interface IPedidoRepositorio
    {
        Task<Pedido> CrearAsync(Pedido p);
        Task<Pedido> ObtenerPorIdAsync(int id);
    }
}
