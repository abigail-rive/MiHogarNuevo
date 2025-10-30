// Models/EstadoVisita.cs
using System.ComponentModel.DataAnnotations;

namespace MiHogarNuevo.Models
{
    public class EstadoVisita
    {
        [Key]
        public int ID_EstadoVisita { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Nombre { get; set; } = string.Empty;
        
        public ICollection<Visita> Visitas { get; set; } = new List<Visita>();
    }
}