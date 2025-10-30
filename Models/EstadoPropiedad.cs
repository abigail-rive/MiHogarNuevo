// Models/EstadoPropiedad.cs
using System.ComponentModel.DataAnnotations;

namespace MiHogarNuevo.Models
{
    public class EstadoPropiedad
    {
        [Key]
        public int ID_EstadoPropiedad { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Nombre { get; set; } = string.Empty;
        
        public ICollection<Propiedad> Propiedades { get; set; } = new List<Propiedad>();
    }
}