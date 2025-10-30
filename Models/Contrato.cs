// Models/Contrato.cs
using System.ComponentModel.DataAnnotations;

namespace MiHogarNuevo.Models
{
    public class Contrato
    {
        [Key]
        public int ID_Contrato { get; set; }
        
        [Required]
        public int ID_Propiedad { get; set; }
        [Required]
        public int ID_UsuarioCliente { get; set; }
        [Required]
        public int ID_TipoContrato { get; set; }
        [Required]
        public int ID_EstadoContrato { get; set; }

        [Required]
        public DateTime Fecha_Inicio { get; set; }
        public DateTime? Fecha_Fin { get; set; }
        public decimal? Precio_Final { get; set; }
        public decimal? Precio_Mensual { get; set; }
        public decimal? Deposito { get; set; }
        public string? Nota { get; set; }
        public DateTime Creado_En { get; set; } = DateTime.UtcNow;

        // Relaciones
        public Propiedad Propiedad { get; set; } = null!;
        public Usuario UsuarioCliente { get; set; } = null!;
        public TipoContrato TipoContrato { get; set; } = null!;
        public EstadoContrato EstadoContrato { get; set; } = null!;
        
        public ICollection<ContratoDocumento> Documentos { get; set; } = new List<ContratoDocumento>();
        public ICollection<Pago> Pagos { get; set; } = new List<Pago>();
    }
}