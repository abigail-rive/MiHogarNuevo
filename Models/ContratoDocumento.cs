// Models/ContratoDocumento.cs
using System.ComponentModel.DataAnnotations;

namespace MiHogarNuevo.Models
{
    public class ContratoDocumento
    {
        [Key]
        public int ID_Documento { get; set; }
        
        [Required]
        public int ID_Contrato { get; set; }

        [Required]
        [StringLength(50)]
        public string Tipo { get; set; } = string.Empty;
        [Required]
        public string Url { get; set; } = string.Empty;
        public DateTime Subido_En { get; set; } = DateTime.UtcNow;

        public Contrato Contrato { get; set; } = null!;
    }
}