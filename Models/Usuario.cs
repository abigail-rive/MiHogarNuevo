// Models/Usuario.cs
using System.ComponentModel.DataAnnotations;

namespace MiHogarNuevo.Models
{
    public class Usuario
    {
        [Key]
        public int ID_Usuario { get; set; }
        
        [Required]
        public int ID_Rol { get; set; }
        [Required]
        [StringLength(50)]
        public string Nombre { get; set; } = string.Empty;
        [Required]
        [StringLength(50)]
        public string Apellido { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        [Required]
        public byte[] Contrasena_Hash { get; set; } = [];
        [Required]
        public byte[] Contrasena_Salt { get; set; } = [];
        public bool Activo { get; set; } = true;
        public DateTime Creado_En { get; set; } = DateTime.UtcNow;
        public DateTime? Actualizado_En { get; set; }

        // Relaciones
        public Rol Rol { get; set; } = null!;
        public Agente? Agente { get; set; }
        
        public ICollection<Propiedad> PropiedadesCreadas { get; set; } = new List<Propiedad>();
        public ICollection<Consulta> Consultas { get; set; } = new List<Consulta>();
        public ICollection<Contrato> ContratosCliente { get; set; } = new List<Contrato>();
        public ICollection<Favorito> Favoritos { get; set; } = new List<Favorito>();
        public ICollection<Visita> VisitasCliente { get; set; } = new List<Visita>();
    }
}