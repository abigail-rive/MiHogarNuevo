// Models/Visita.cs
using System.ComponentModel.DataAnnotations;

namespace MiHogarNuevo.Models
{
    public class Visita
    {
        [Key]
        public int ID_Visita { get; set; }
        
        [Required]
        public int ID_Propiedad { get; set; }
        public int? ID_UsuarioCliente { get; set; }
        [Required]
        public int ID_Agente { get; set; }
        [Required]
        public int ID_EstadoVisita { get; set; }

        [Required]
        public DateTime Inicio { get; set; }
        [Required]
        public DateTime Fin { get; set; }
        public string? Canal { get; set; }
        public string? Observaciones { get; set; }

        // Relaciones
        public Propiedad Propiedad { get; set; } = null!;
        public Usuario? UsuarioCliente { get; set; }
        public Agente Agente { get; set; } = null!;
        public EstadoVisita EstadoVisita { get; set; } = null!;
    }
}