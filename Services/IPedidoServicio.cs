using BoticaOnlineAPI.DTOs;
using BoticaOnlineAPI.Models;
namespace BoticaOnlineAPI.Services
{
    public interface IPedidoServicio
    {
        Task<Pedido> CrearPedidoAsync(CrearPedidoDto dto);
        Task<Pedido> ObtenerPorIdAsync(int id);
    }
}
