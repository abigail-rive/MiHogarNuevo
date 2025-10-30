// Models/Direccion.cs
using System.ComponentModel.DataAnnotations;

namespace MiHogarNuevo.Models
{
    public class Direccion
    {
        [Key]
        public int ID_Direccion { get; set; }
        
        [Required]
        public int ID_Ubicacion { get; set; }

        [Required]
        public string Linea1 { get; set; } = string.Empty;
        public string? Linea2 { get; set; }
        public string? Codigo_Postal { get; set; }
        public decimal? Lat { get; set; }
        public decimal? Lng { get; set; }

        public Ubicacion Ubicacion { get; set; } = null!;
        public ICollection<Propiedad> Propiedades { get; set; } = new List<Propiedad>();
    }
}