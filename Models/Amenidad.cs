// Models/Amenidad.cs
using System.ComponentModel.DataAnnotations;

namespace MiHogarNuevo.Models
{
    public class Amenidad
    {
        [Key]
        public int ID_Amenidad { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;
        
        public ICollection<PropiedadAmenidad> Propiedades { get; set; } = new List<PropiedadAmenidad>();
    }
}