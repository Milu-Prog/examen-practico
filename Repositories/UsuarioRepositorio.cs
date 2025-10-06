using BoticaOnlineAPI.Data;
using BoticaOnlineAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BoticaOnlineAPI.Repositories
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly ApplicationDbContext _context;
        public UsuarioRepositorio(ApplicationDbContext context) => _context = context;

        public async Task<Usuario> ObtenerPorUsernameAsync(string username) =>
            await _context.Usuarios.FirstOrDefaultAsync(u => u.Username == username);

        public async Task<Usuario> CrearAsync(Usuario u) { _context.Usuarios.Add(u); await _context.SaveChangesAsync(); return u; }
    }
}
