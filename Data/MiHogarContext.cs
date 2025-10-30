// Data/MiHogarContext.cs//
using Microsoft.EntityFrameworkCore;
using MiHogarNuevo.Models;

namespace MiHogarNuevo.Data
{
    public class MiHogarContext : DbContext
    {
        public MiHogarContext(DbContextOptions<MiHogarContext> options) : base(options) { }

        // PRINCIPALES
        public DbSet<Propiedad> Propiedades { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Agente> Agentes { get; set; }
        public DbSet<Contrato> Contratos { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<Consulta> Consultas { get; set; }
        public DbSet<Visita> Visitas { get; set; }
        public DbSet<Direccion> Direcciones { get; set; }
        public DbSet<PropiedadImagen> PropiedadImagenes { get; set; }
        public DbSet<Favorito> Favoritos { get; set; }

        // CATÁLOGOS
        public DbSet<TipoPropiedad> TiposPropiedad { get; set; }
        public DbSet<EstadoPropiedad> EstadosPropiedad { get; set; }
        public DbSet<TipoContrato> TiposContrato { get; set; }
        public DbSet<EstadoContrato> EstadosContrato { get; set; }
        public DbSet<MetodoPago> MetodosPago { get; set; }
        public DbSet<EstadoPago> EstadosPago { get; set; }
        public DbSet<EstadoVisita> EstadosVisita { get; set; }
        public DbSet<Amenidad> Amenidades { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Ubicacion> Ubicaciones { get; set; }

        // SECUNDARIOS
        public DbSet<ContratoDocumento> ContratoDocumentos { get; set; }
        public DbSet<PropiedadAmenidad> PropiedadAmenidades { get; set; }
        public DbSet<PagoEstado> PagoEstados { get; set; }

                protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // Precisiones decimales
    modelBuilder.Entity<Propiedad>(e => e.Property(p => p.Precio).HasPrecision(18, 2));
    modelBuilder.Entity<Propiedad>(e => e.Property(p => p.Area).HasPrecision(10, 2));
    modelBuilder.Entity<Contrato>(e => e.Property(c => c.Precio_Final).HasPrecision(18, 2));
    modelBuilder.Entity<Contrato>(e => e.Property(c => c.Precio_Mensual).HasPrecision(18, 2));
    modelBuilder.Entity<Contrato>(e => e.Property(c => c.Deposito).HasPrecision(18, 2));
    modelBuilder.Entity<Pago>(e => e.Property(p => p.Monto).HasPrecision(18, 2));
    modelBuilder.Entity<Direccion>(e => e.Property(d => d.Lat).HasPrecision(10, 7));
    modelBuilder.Entity<Direccion>(e => e.Property(d => d.Lng).HasPrecision(10, 7));

    // Claves compuestas
    modelBuilder.Entity<Favorito>().HasKey(f => new { f.ID_Usuario, f.ID_Propiedad });
    modelBuilder.Entity<PropiedadAmenidad>().HasKey(pa => new { pa.ID_Propiedad, pa.ID_Amenidad });

    // Relaciones N:N PropiedadAmenidad
    modelBuilder.Entity<PropiedadAmenidad>()
        .HasOne(pa => pa.Propiedad).WithMany(p => p.Amenidades)
        .HasForeignKey(pa => pa.ID_Propiedad);
    modelBuilder.Entity<PropiedadAmenidad>()
        .HasOne(pa => pa.Amenidad).WithMany(a => a.Propiedades)
        .HasForeignKey(pa => pa.ID_Amenidad);

    // Relación uno-a-uno Agente-Usuario
    modelBuilder.Entity<Agente>()
        .HasOne(a => a.Usuario).WithOne(u => u.Agente)
        .HasForeignKey<Agente>(a => a.ID_Usuario);

    // 🛡️ TODO RESTRICT - NUNCA MÁS ERRORES CASCADE!
    modelBuilder.Entity<Contrato>()
        .HasOne(c => c.UsuarioCliente).WithMany(u => u.ContratosCliente)
        .HasForeignKey(c => c.ID_UsuarioCliente)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<Visita>()
        .HasOne(v => v.UsuarioCliente).WithMany(u => u.VisitasCliente)
        .HasForeignKey(v => v.ID_UsuarioCliente)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<Favorito>()
        .HasOne(f => f.Usuario).WithMany(u => u.Favoritos)
        .HasForeignKey(f => f.ID_Usuario)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<Consulta>()
        .HasOne(c => c.Usuario).WithMany(u => u.Consultas)
        .HasForeignKey(c => c.ID_Usuario)
        .OnDelete(DeleteBehavior.Restrict);

            // 🔥 ÚLTIMA LÍNEA - VISITAS-PROPIEDADES
            modelBuilder.Entity<Visita>()
                .HasOne(v => v.Propiedad).WithMany(p => p.Visitas)
                .HasForeignKey(v => v.ID_Propiedad)
                .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<PagoEstado>()
    .HasOne(pe => pe.Pago)
    .WithMany(p => p.HistorialEstados)
    .HasForeignKey(pe => pe.ID_Pago)
    .OnDelete(DeleteBehavior.Restrict);
}
    }
}