namespace BoticaOnlineAPI.Models
{
    public class RecetaMedica
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }
        public string NombreArchivo { get; set; }
        public string RutaArchivo { get; set; }
        public bool Validada { get; set; } = false;
        public DateTime FechaSubida { get; set; } = DateTime.UtcNow;
    }
}
