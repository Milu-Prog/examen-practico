using BoticaOnlineAPI.DTOs;
namespace BoticaOnlineAPI.Services
{
    public interface IClienteServicio
    {
        Task<IEnumerable<ClienteDto>> ObtenerTodosAsync();
        Task<ClienteDto> ObtenerPorIdAsync(int id);
        Task<ClienteDto> CrearAsync(CrearClienteDto dto);
    }
}
