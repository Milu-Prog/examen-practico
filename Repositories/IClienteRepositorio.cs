using BoticaOnlineAPI.Models;
namespace BoticaOnlineAPI.Repositories
{
    public interface IClienteRepositorio
    {
        Task<IEnumerable<Cliente>> ObtenerTodosAsync();
        Task<Cliente> ObtenerPorIdAsync(int id);
        Task<Cliente> CrearAsync(Cliente c);
    }
}
