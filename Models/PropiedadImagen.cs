// Models/PropiedadImagen.cs
using System.ComponentModel.DataAnnotations;

namespace MiHogarNuevo.Models
{
    public class PropiedadImagen
    {
        [Key]
        public int ID_Imagen { get; set; }
        
        [Required]
        public int ID_Propiedad { get; set; }

        [Required]
        public string Url { get; set; } = string.Empty;
        public bool Es_Portada { get; set; } = false;
        public short Orden { get; set; } = 1;

        public Propiedad Propiedad { get; set; } = null!;
    }
}