using BoticaOnlineAPI.Models;
namespace BoticaOnlineAPI.Repositories
{
    public interface IUsuarioRepositorio
    {
        Task<Usuario> ObtenerPorUsernameAsync(string username);
        Task<Usuario> CrearAsync(Usuario u);
    }
}
