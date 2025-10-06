namespace BoticaOnlineAPI.Models
{
    public enum EstadoPedido { Pendiente, Procesando, Enviado, Entregado, Cancelado }

    public class Pedido
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }
        public List<DetallePedido> Detalles { get; set; } = new();
        public decimal Total { get; set; }
        public EstadoPedido Estado { get; set; } = EstadoPedido.Pendiente;
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public DateTime? FechaEntrega { get; set; }
        public int? RecetaMedicaId { get; set; }
        public RecetaMedica RecetaMedica { get; set; }
    }
}
