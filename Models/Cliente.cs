using System.ComponentModel.DataAnnotations;

namespace BoticaOnlineAPI.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        [Required] public string NombreCompleto { get; set; }
        [Required] public string Correo { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }
        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
    }
}
