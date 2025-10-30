// Models/Pago.cs
using System.ComponentModel.DataAnnotations;

namespace MiHogarNuevo.Models
{
    public class Pago
    {
        [Key]
        public int ID_Pago { get; set; }
        
        [Required]
        public int ID_Contrato { get; set; }
        [Required]
        public int ID_MetodoPago { get; set; }
        [Required]
        public int ID_EstadoPago { get; set; }

        [Required]
        public DateTime Fecha_Pago { get; set; }
        [Required]
        [Range(0, 1000000)]
        public decimal Monto { get; set; }
        public string Moneda { get; set; } = "USD";
        public string? Referencia_Externa { get; set; }
        public string? Nota { get; set; }

        // Relaciones
        public Contrato Contrato { get; set; } = null!;
        public MetodoPago MetodoPago { get; set; } = null!;
        public EstadoPago EstadoPago { get; set; } = null!;
        
        public ICollection<PagoEstado> HistorialEstados { get; set; } = new List<PagoEstado>();
    }
}