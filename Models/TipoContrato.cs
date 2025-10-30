// Models/TipoContrato.cs
using System.ComponentModel.DataAnnotations;

namespace MiHogarNuevo.Models
{
    public class TipoContrato
    {
        [Key]
        public int ID_TipoContrato { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Nombre { get; set; } = string.Empty;
        
        public ICollection<Contrato> Contratos { get; set; } = new List<Contrato>();
    }
}