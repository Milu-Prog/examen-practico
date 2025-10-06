using BoticaOnlineAPI.Models;
namespace BoticaOnlineAPI.Repositories
{
    public interface IRecetaRepositorio
    {
        Task<RecetaMedica> CrearAsync(RecetaMedica r);
        Task<RecetaMedica> ObtenerPorIdAsync(int id);
    }
}
