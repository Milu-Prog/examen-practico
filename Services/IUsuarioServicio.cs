using System.Threading.Tasks;
using BoticaOnlineAPI.DTOs;
using BoticaOnlineAPI.Models;
namespace BoticaOnlineAPI.Services
{
    public interface IUsuarioServicio
    {
        Task<Usuario> RegisterAsync(string username, string password, string rol = "user");
        Task<string> AuthenticateAsync(string username, string password);
    }
}
