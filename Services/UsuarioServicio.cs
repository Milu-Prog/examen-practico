using BoticaOnlineAPI.Models;
using BoticaOnlineAPI.Repositories;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BoticaOnlineAPI.Services
{
    public class UsuarioServicio : IUsuarioServicio
    {
        private readonly IUsuarioRepositorio _repo;
        private readonly IConfiguration _config;
        public UsuarioServicio(IUsuarioRepositorio repo, IConfiguration config) { _repo = repo; _config = config; }

        public async Task<Usuario> RegisterAsync(string username, string password, string rol = "user")
        {
            var existing = await _repo.ObtenerPorUsernameAsync(username);
            if (existing != null) throw new ArgumentException("Username ya existe");
            var hash = BCrypt.Net.BCrypt.HashPassword(password);
            var u = new Usuario { Username = username, PasswordHash = hash, Rol = rol };
            return await _repo.CrearAsync(u);
        }

        public async Task<string> AuthenticateAsync(string username, string password)
        {
            var u = await _repo.ObtenerPorUsernameAsync(username);
            if (u == null) throw new KeyNotFoundException("Usuario no encontrado");
            if (!BCrypt.Net.BCrypt.Verify(password, u.PasswordHash)) throw new UnauthorizedAccessException("Credenciales inválidas");
            var jwtSection = _config.GetSection("JwtSettings");
            var secret = jwtSection.GetValue<string>("Secret");
            var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, u.Username), new Claim(ClaimTypes.Role, u.Rol) }),
                Expires = DateTime.UtcNow.AddMinutes(jwtSection.GetValue<int>("ExpiryMinutes")),
                SigningCredentials = creds
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
