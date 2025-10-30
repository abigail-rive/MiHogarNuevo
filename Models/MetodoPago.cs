// Models/MetodoPago.cs
using System.ComponentModel.DataAnnotations;

namespace MiHogarNuevo.Models
{
    public class MetodoPago
    {
        [Key]
        public int ID_MetodoPago { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Nombre { get; set; } = string.Empty;
        
        public ICollection<Pago> Pagos { get; set; } = new List<Pago>();
    }
}