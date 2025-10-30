// Models/Consulta.cs
using System.ComponentModel.DataAnnotations;

namespace MiHogarNuevo.Models
{
    public class Consulta
    {
        [Key]
        public int ID_Consulta { get; set; }
        
        [Required]
        public int ID_Propiedad { get; set; }
        public int? ID_Usuario { get; set; }

        public string? Nombre { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        public string? Telefono { get; set; }
        public string? Mensaje { get; set; }
        public string? Fuente { get; set; }
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public string? Estado { get; set; }

        // Relaciones
        public Propiedad Propiedad { get; set; } = null!;
        public Usuario? Usuario { get; set; }
    }
}