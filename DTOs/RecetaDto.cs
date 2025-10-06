namespace BoticaOnlineAPI.DTOs
{
    public class RecetaDto
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public string NombreArchivo { get; set; }
        public string RutaArchivo { get; set; }
        public bool Validada { get; set; }
    }
}
