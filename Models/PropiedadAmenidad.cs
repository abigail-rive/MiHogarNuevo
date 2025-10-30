// Models/PropiedadAmenidad.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiHogarNuevo.Models
{
    public class PropiedadAmenidad
    {
        [Key, Column(Order = 0)]
        public int ID_Propiedad { get; set; }
        [Key, Column(Order = 1)]
        public int ID_Amenidad { get; set; }
        public string? Valor { get; set; }

        public Propiedad Propiedad { get; set; } = null!;
        public Amenidad Amenidad { get; set; } = null!;
    }
}