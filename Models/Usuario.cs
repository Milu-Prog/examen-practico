using System.ComponentModel.DataAnnotations;

namespace BoticaOnlineAPI.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        [Required] public string Username { get; set; }
        [Required] public string PasswordHash { get; set; }
        public string Rol { get; set; } = "user"; // user or admin
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}
