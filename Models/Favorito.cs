// Models/Favorito.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiHogarNuevo.Models
{
    public class Favorito
    {
        [Key, Column(Order = 0)]
        public int ID_Usuario { get; set; }
        [Key, Column(Order = 1)]
        public int ID_Propiedad { get; set; }
        public DateTime Fecha { get; set; } = DateTime.UtcNow;

        public Usuario Usuario { get; set; } = null!;
        public Propiedad Propiedad { get; set; } = null!;
    }
}