// Models/TipoPropiedad.cs
using System.ComponentModel.DataAnnotations;

namespace MiHogarNuevo.Models
{
    public class TipoPropiedad
    {
        [Key]
        public int ID_TipoPropiedad { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        
        public ICollection<Propiedad> Propiedades { get; set; } = new List<Propiedad>();
    }
}