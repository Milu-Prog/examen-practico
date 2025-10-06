using System.Threading.Tasks;
using BoticaOnlineAPI.DTOs;
using BoticaOnlineAPI.Models;
namespace BoticaOnlineAPI.Services
{
    public interface IRecetaServicio
    {
        Task<RecetaMedica> SubirRecetaAsync(int clienteId, string ruta, string nombreArchivo);
        Task<RecetaMedica> ObtenerPorIdAsync(int id);
    }
}
