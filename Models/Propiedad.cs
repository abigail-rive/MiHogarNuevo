// Models/Propiedad.cs
using System.ComponentModel.DataAnnotations;

namespace MiHogarNuevo.Models
{
    public class Propiedad
    {
        [Key]
        public int ID_Propiedad { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Titulo { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string? Descripcion { get; set; }
        
        [Required]
        [Range(0, 10000000)]
        public decimal Precio { get; set; }
        
        public string Moneda { get; set; } = "USD";
        public decimal? Area { get; set; }
        [Display(Name = "Foto Principal")]
        public string? RutaImagen { get; set; } = null;

        public byte? Numero_Habitaciones { get; set; }
        public byte? Numero_Banos { get; set; }
        public byte? Parqueos { get; set; }
        public short? Fecha_Construccion { get; set; }
        
        [Required]
        public int ID_TipoPropiedad { get; set; }
        [Required]
        public int ID_EstadoPropiedad { get; set; }
        [Required]
        public int ID_Direccion { get; set; }
        [Required]
        public int Creado_Por { get; set; }
        public int? ID_Agente { get; set; }
        
        public DateTime? Publicada_En { get; set; }
        public DateTime Creado_En { get; set; } = DateTime.UtcNow;
        public DateTime? Actualizado_En { get; set; }

        // Relaciones
        public TipoPropiedad TipoPropiedad { get; set; } = null!;
        public EstadoPropiedad EstadoPropiedad { get; set; } = null!;
        public Direccion Direccion { get; set; } = null!;
        public Usuario UsuarioCreador { get; set; } = null!;
        public Agente? Agente { get; set; }
        
        public ICollection<Consulta> Consultas { get; set; } = new List<Consulta>();
        public ICollection<Contrato> Contratos { get; set; } = new List<Contrato>();
        public ICollection<Favorito> Favoritos { get; set; } = new List<Favorito>();
        public ICollection<PropiedadAmenidad> Amenidades { get; set; } = new List<PropiedadAmenidad>();
        public ICollection<PropiedadImagen> Imagenes { get; set; } = new List<PropiedadImagen>();
        public ICollection<Visita> Visitas { get; set; } = new List<Visita>();
    }
}