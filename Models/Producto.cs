using System.ComponentModel.DataAnnotations;

namespace BoticaOnlineAPI.Models
{
    public class Producto
    {
        public int Id { get; set; }
        [Required] public string Nombre { get; set; }
        public string Categoria { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public bool Eliminado { get; set; } = false;
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}
