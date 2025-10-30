// Models/Agente.cs
using System.ComponentModel.DataAnnotations;

namespace MiHogarNuevo.Models
{
    public class Agente
    {
        [Key]
        public int ID_Agente { get; set; }

        [Required]
        [StringLength(20)]
        public string Licencia { get; set; } = string.Empty;
        public DateTime Fecha_Registro { get; set; } = DateTime.UtcNow;
        public string? Nota { get; set; }

        // Relación uno-a-uno con Usuario
        public int ID_Usuario { get; set; }
        public Usuario Usuario { get; set; } = null!;
        
        public ICollection<Propiedad> Propiedades { get; set; } = new List<Propiedad>();
        public ICollection<Visita> Visitas { get; set; } = new List<Visita>();
    }
}