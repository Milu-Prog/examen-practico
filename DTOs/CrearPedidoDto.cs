using System.ComponentModel.DataAnnotations;
namespace BoticaOnlineAPI.DTOs
{
    public class CrearPedidoDto
    {
        [Required] public int ClienteId { get; set; }
        [Required] public List<CrearDetallePedidoDto> Items { get; set; }
        public int? RecetaMedicaId { get; set; }
    }

    public class CrearDetallePedidoDto
    {
        [Required] public int ProductoId { get; set; }
        [Required] public int Cantidad { get; set; }
    }
}
