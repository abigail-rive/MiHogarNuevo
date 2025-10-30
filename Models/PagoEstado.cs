// Models/PagoEstado.cs
using System.ComponentModel.DataAnnotations;

namespace MiHogarNuevo.Models
{
    public class PagoEstado
    {
        [Key]
        public int ID_PagoEstado { get; set; }
        
        [Required]
        public int ID_Pago { get; set; }
        [Required]
        public int ID_EstadoPago { get; set; }

        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public string? Nota { get; set; }

        public Pago Pago { get; set; } = null!;
        public EstadoPago EstadoPago { get; set; } = null!;
    }
}