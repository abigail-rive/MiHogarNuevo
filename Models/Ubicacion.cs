// Models/Ubicacion.cs
using System.ComponentModel.DataAnnotations;

namespace MiHogarNuevo.Models
{
    public class Ubicacion
    {
        [Key]
        public int ID_Ubicacion { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Pais { get; set; } = "México";
        public string? Departamento { get; set; }
        public string? Municipio { get; set; }
        public string? Colonia { get; set; }
        
        public ICollection<Direccion> Direcciones { get; set; } = new List<Direccion>();
    }
}