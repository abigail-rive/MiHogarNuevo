// Models/EstadoPago.cs
using System.ComponentModel.DataAnnotations;

namespace MiHogarNuevo.Models
{
    public class EstadoPago
    {
        [Key]
        public int ID_EstadoPago { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Nombre { get; set; } = string.Empty;
        
        public ICollection<Pago> Pagos { get; set; } = new List<Pago>();
        public ICollection<PagoEstado> Historial { get; set; } = new List<PagoEstado>();
    }
}