using System.ComponentModel.DataAnnotations;
namespace BoticaOnlineAPI.DTOs
{
    public class CrearClienteDto
    {
        [Required] public string NombreCompleto { get; set; }
        [Required] public string Correo { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }
    }
}
