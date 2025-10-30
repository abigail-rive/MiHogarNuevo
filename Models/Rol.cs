// Models/Rol.cs
using System.ComponentModel.DataAnnotations;

namespace MiHogarNuevo.Models
{
    public class Rol
    {
        [Key]
        public int ID_Rol { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        
        public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
    }
}