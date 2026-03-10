namespace CompetenciaProgramacion.Models
{
    public class AdministracionViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string Carrera { get; set; } = string.Empty;
        public EstadoSolicitud Estado { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string? ComentarioAdmin { get; set; }
        public IList<string> Roles { get; set; } = new List<string>();
    }

    public class CambioEstadoViewModel
    {
        public string UsuarioId { get; set; } = string.Empty;
        public EstadoSolicitud NuevoEstado { get; set; }
        public string? Comentario { get; set; }
    }
}