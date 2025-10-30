// Models/EstadoContrato.cs
using System.ComponentModel.DataAnnotations;

namespace MiHogarNuevo.Models
{
    public class EstadoContrato
    {
        [Key]
        public int ID_EstadoContrato { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Nombre { get; set; } = string.Empty;
        
        public ICollection<Contrato> Contratos { get; set; } = new List<Contrato>();
    }
}