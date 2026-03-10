using Microsoft.AspNetCore.Identity;

namespace CompetenciaProgramacion.Models
{
    public class Estudiante : IdentityUser
    {
        public string NombreCompleto { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string Carrera { get; set; } = string.Empty;
        public EstadoSolicitud Estado { get; set; } = EstadoSolicitud.Pendiente;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
        public string? ComentarioAdmin { get; set; }
    }

    public enum EstadoSolicitud
    {
        Pendiente,
        Aprobado,
        Rechazado
    }
}