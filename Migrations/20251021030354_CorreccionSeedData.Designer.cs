// Migrations/20251021030354_CorreccionSeedData.Designer.cs
using System;
using MiHogarNuevo.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace MiHogarNuevo.Migrations
{
    [DbContext(typeof(MiHogarContext))]
    [Migration("20251021030354_CorreccionSeedData")]
    partial class CorreccionSeedData
    {
        /// <inheritdoc />
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "8.0.0")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("MiHogarNuevo.Models.Agente", b =>
                {
                    b.Property<int>("ID_Agente")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ID_Agente"));

                    b.Property<DateTime>("Fecha_Registro")
                        .HasColumnType("datetime2");

                    b.Property<int>("ID_Usuario")
                        .HasColumnType("int");

                    b.Property<string>("Licencia")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("Nota")
                        .HasColumnType("nvarchar(max)");

                    b.HasKey("ID_Agente");

                    b.HasIndex("ID_Usuario")
                        .IsUnique();

                    b.ToTable("Agentes");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Amenidad", b =>
                {
                    b.Property<int>("ID_Amenidad")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ID_Amenidad"));

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.HasKey("ID_Amenidad");

                    b.ToTable("Amenidades");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Consulta", b =>
                {
                    b.Property<int>("ID_Consulta")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ID_Consulta"));

                    b.Property<string>("Email")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Estado")
                        .HasColumnType("nvarchar(max)");

                    b.Property<DateTime>("Fecha")
                        .HasColumnType("datetime2");

                    b.Property<string>("Fuente")
                        .HasColumnType("nvarchar(max)");

                    b.Property<int>("ID_Propiedad")
                        .HasColumnType("int");

                    b.Property<int?>("ID_Usuario")
                        .HasColumnType("int");

                    b.Property<string>("Mensaje")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Nombre")
                        .HasColumnType("nvarchar(max)");

                    b.Property<int>("PropiedadID_Propiedad")
                        .HasColumnType("int");

                    b.Property<string>("Telefono")
                        .HasColumnType("nvarchar(max)");

                    b.HasKey("ID_Consulta");

                    b.HasIndex("ID_Usuario");

                    b.HasIndex("PropiedadID_Propiedad");

                    b.ToTable("Consultas");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Contrato", b =>
                {
                    b.Property<int>("ID_Contrato")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ID_Contrato"));

                    b.Property<DateTime>("Creado_En")
                        .HasColumnType("datetime2");

                    b.Property<decimal?>("Deposito")
                        .HasPrecision(18, 2)
                        .HasColumnType("decimal(18,2)");

                    b.Property<int>("EstadoContratoID_EstadoContrato")
                        .HasColumnType("int");

                    b.Property<DateTime?>("Fecha_Fin")
                        .HasColumnType("datetime2");

                    b.Property<DateTime>("Fecha_Inicio")
                        .HasColumnType("datetime2");

                    b.Property<int>("ID_EstadoContrato")
                        .HasColumnType("int");

                    b.Property<int>("ID_Propiedad")
                        .HasColumnType("int");

                    b.Property<int>("ID_TipoContrato")
                        .HasColumnType("int");

                    b.Property<int>("ID_UsuarioCliente")
                        .HasColumnType("int");

                    b.Property<string>("Nota")
                        .HasColumnType("nvarchar(max)");

                    b.Property<decimal?>("Precio_Final")
                        .HasPrecision(18, 2)
                        .HasColumnType("decimal(18,2)");

                    b.Property<decimal?>("Precio_Mensual")
                        .HasPrecision(18, 2)
                        .HasColumnType("decimal(18,2)");

                    b.Property<int>("PropiedadID_Propiedad")
                        .HasColumnType("int");

                    b.Property<int>("TipoContratoID_TipoContrato")
                        .HasColumnType("int");

                    b.HasKey("ID_Contrato");

                    b.HasIndex("EstadoContratoID_EstadoContrato");

                    b.HasIndex("ID_UsuarioCliente");

                    b.HasIndex("PropiedadID_Propiedad");

                    b.HasIndex("TipoContratoID_TipoContrato");

                    b.ToTable("Contratos");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.ContratoDocumento", b =>
                {
                    b.Property<int>("ID_Documento")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ID_Documento"));

                    b.Property<int>("ContratoID_Contrato")
                        .HasColumnType("int");

                    b.Property<int>("ID_Contrato")
                        .HasColumnType("int");

                    b.Property<DateTime>("Subido_En")
                        .HasColumnType("datetime2");

                    b.Property<string>("Tipo")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<string>("Url")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.HasKey("ID_Documento");

                    b.HasIndex("ContratoID_Contrato");

                    b.ToTable("ContratoDocumentos");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Direccion", b =>
                {
                    b.Property<int>("ID_Direccion")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ID_Direccion"));

                    b.Property<string>("Codigo_Postal")
                        .HasColumnType("nvarchar(max)");

                    b.Property<int>("ID_Ubicacion")
                        .HasColumnType("int");

                    b.Property<decimal?>("Lat")
                        .HasPrecision(10, 7)
                        .HasColumnType("decimal(10,7)");

                    b.Property<string>("Linea1")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Linea2")
                        .HasColumnType("nvarchar(max)");

                    b.Property<decimal?>("Lng")
                        .HasPrecision(10, 7)
                        .HasColumnType("decimal(10,7)");

                    b.Property<int>("UbicacionID_Ubicacion")
                        .HasColumnType("int");

                    b.HasKey("ID_Direccion");

                    b.HasIndex("UbicacionID_Ubicacion");

                    b.ToTable("Direcciones");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.EstadoContrato", b =>
                {
                    b.Property<int>("ID_EstadoContrato")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ID_EstadoContrato"));

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.HasKey("ID_EstadoContrato");

                    b.ToTable("EstadosContrato");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.EstadoPago", b =>
                {
                    b.Property<int>("ID_EstadoPago")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ID_EstadoPago"));

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.HasKey("ID_EstadoPago");

                    b.ToTable("EstadosPago");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.EstadoPropiedad", b =>
                {
                    b.Property<int>("ID_EstadoPropiedad")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ID_EstadoPropiedad"));

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.HasKey("ID_EstadoPropiedad");

                    b.ToTable("EstadosPropiedad");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.EstadoVisita", b =>
                {
                    b.Property<int>("ID_EstadoVisita")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ID_EstadoVisita"));

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.HasKey("ID_EstadoVisita");

                    b.ToTable("EstadosVisita");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Favorito", b =>
                {
                    b.Property<int>("ID_Usuario")
                        .HasColumnType("int")
                        .HasColumnOrder(0);

                    b.Property<int>("ID_Propiedad")
                        .HasColumnType("int")
                        .HasColumnOrder(1);

                    b.Property<DateTime>("Fecha")
                        .HasColumnType("datetime2");

                    b.HasKey("ID_Usuario", "ID_Propiedad");

                    b.HasIndex("ID_Propiedad");

                    b.ToTable("Favoritos");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.MetodoPago", b =>
                {
                    b.Property<int>("ID_MetodoPago")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ID_MetodoPago"));

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.HasKey("ID_MetodoPago");

                    b.ToTable("MetodosPago");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Pago", b =>
                {
                    b.Property<int>("ID_Pago")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ID_Pago"));

                    b.Property<int>("ContratoID_Contrato")
                        .HasColumnType("int");

                    b.Property<int>("EstadoPagoID_EstadoPago")
                        .HasColumnType("int");

                    b.Property<DateTime>("Fecha_Pago")
                        .HasColumnType("datetime2");

                    b.Property<int>("ID_Contrato")
                        .HasColumnType("int");

                    b.Property<int>("ID_EstadoPago")
                        .HasColumnType("int");

                    b.Property<int>("ID_MetodoPago")
                        .HasColumnType("int");

                    b.Property<int>("MetodoPagoID_MetodoPago")
                        .HasColumnType("int");

                    b.Property<string>("Moneda")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.Property<decimal>("Monto")
                        .HasPrecision(18, 2)
                        .HasColumnType("decimal(18,2)");

                    b.Property<string>("Nota")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Referencia_Externa")
                        .HasColumnType("nvarchar(max)");

                    b.HasKey("ID_Pago");

                    b.HasIndex("ContratoID_Contrato");

                    b.HasIndex("EstadoPagoID_EstadoPago");

                    b.HasIndex("MetodoPagoID_MetodoPago");

                    b.ToTable("Pagos");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.PagoEstado", b =>
                {
                    b.Property<int>("ID_PagoEstado")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ID_PagoEstado"));

                    b.Property<int>("EstadoPagoID_EstadoPago")
                        .HasColumnType("int");

                    b.Property<DateTime>("Fecha")
                        .HasColumnType("datetime2");

                    b.Property<int>("ID_EstadoPago")
                        .HasColumnType("int");

                    b.Property<int>("ID_Pago")
                        .HasColumnType("int");

                    b.Property<string>("Nota")
                        .HasColumnType("nvarchar(max)");

                    b.HasKey("ID_PagoEstado");

                    b.HasIndex("EstadoPagoID_EstadoPago");

                    b.HasIndex("ID_Pago");

                    b.ToTable("PagoEstados");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Propiedad", b =>
                {
                    b.Property<int>("ID_Propiedad")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ID_Propiedad"));

                    b.Property<DateTime?>("Actualizado_En")
                        .HasColumnType("datetime2");

                    b.Property<int?>("AgenteID_Agente")
                        .HasColumnType("int");

                    b.Property<decimal?>("Area")
                        .HasPrecision(10, 2)
                        .HasColumnType("decimal(10,2)");

                    b.Property<DateTime>("Creado_En")
                        .HasColumnType("datetime2");

                    b.Property<int>("Creado_Por")
                        .HasColumnType("int");

                    b.Property<string>("Descripcion")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<int>("DireccionID_Direccion")
                        .HasColumnType("int");

                    b.Property<int>("EstadoPropiedadID_EstadoPropiedad")
                        .HasColumnType("int");

                    b.Property<short?>("Fecha_Construccion")
                        .HasColumnType("smallint");

                    b.Property<int?>("ID_Agente")
                        .HasColumnType("int");

                    b.Property<int>("ID_Direccion")
                        .HasColumnType("int");

                    b.Property<int>("ID_EstadoPropiedad")
                        .HasColumnType("int");

                    b.Property<int>("ID_TipoPropiedad")
                        .HasColumnType("int");

                    b.Property<string>("Moneda")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.Property<byte?>("Numero_Banos")
                        .HasColumnType("tinyint");

                    b.Property<byte?>("Numero_Habitaciones")
                        .HasColumnType("tinyint");

                    b.Property<byte?>("Parqueos")
                        .HasColumnType("tinyint");

                    b.Property<decimal>("Precio")
                        .HasPrecision(18, 2)
                        .HasColumnType("decimal(18,2)");

                    b.Property<DateTime?>("Publicada_En")
                        .HasColumnType("datetime2");

                    b.Property<string>("RutaImagen")
                        .HasColumnType("nvarchar(max)");

                    b.Property<int>("TipoPropiedadID_TipoPropiedad")
                        .HasColumnType("int");

                    b.Property<string>("Titulo")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<int>("UsuarioCreadorID_Usuario")
                        .HasColumnType("int");

                    b.HasKey("ID_Propiedad");

                    b.HasIndex("AgenteID_Agente");

                    b.HasIndex("DireccionID_Direccion");

                    b.HasIndex("EstadoPropiedadID_EstadoPropiedad");

                    b.HasIndex("TipoPropiedadID_TipoPropiedad");

                    b.HasIndex("UsuarioCreadorID_Usuario");

                    b.ToTable("Propiedades");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.PropiedadAmenidad", b =>
                {
                    b.Property<int>("ID_Propiedad")
                        .HasColumnType("int")
                        .HasColumnOrder(0);

                    b.Property<int>("ID_Amenidad")
                        .HasColumnType("int")
                        .HasColumnOrder(1);

                    b.Property<string>("Valor")
                        .HasColumnType("nvarchar(max)");

                    b.HasKey("ID_Propiedad", "ID_Amenidad");

                    b.HasIndex("ID_Amenidad");

                    b.ToTable("PropiedadAmenidades");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.PropiedadImagen", b =>
                {
                    b.Property<int>("ID_Imagen")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ID_Imagen"));

                    b.Property<bool>("Es_Portada")
                        .HasColumnType("bit");

                    b.Property<int>("ID_Propiedad")
                        .HasColumnType("int");

                    b.Property<short>("Orden")
                        .HasColumnType("smallint");

                    b.Property<int>("PropiedadID_Propiedad")
                        .HasColumnType("int");

                    b.Property<string>("Url")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.HasKey("ID_Imagen");

                    b.HasIndex("PropiedadID_Propiedad");

                    b.ToTable("PropiedadImagenes");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Rol", b =>
                {
                    b.Property<int>("ID_Rol")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ID_Rol"));

                    b.Property<string>("Descripcion")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.HasKey("ID_Rol");

                    b.ToTable("Roles");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.TipoContrato", b =>
                {
                    b.Property<int>("ID_TipoContrato")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ID_TipoContrato"));

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.HasKey("ID_TipoContrato");

                    b.ToTable("TiposContrato");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.TipoPropiedad", b =>
                {
                    b.Property<int>("ID_TipoPropiedad")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ID_TipoPropiedad"));

                    b.Property<string>("Descripcion")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.HasKey("ID_TipoPropiedad");

                    b.ToTable("TiposPropiedad");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Ubicacion", b =>
                {
                    b.Property<int>("ID_Ubicacion")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ID_Ubicacion"));

                    b.Property<string>("Colonia")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Departamento")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Municipio")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Pais")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.HasKey("ID_Ubicacion");

                    b.ToTable("Ubicaciones");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Usuario", b =>
                {
                    b.Property<int>("ID_Usuario")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ID_Usuario"));

                    b.Property<bool>("Activo")
                        .HasColumnType("bit");

                    b.Property<DateTime?>("Actualizado_En")
                        .HasColumnType("datetime2");

                    b.Property<string>("Apellido")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<byte[]>("Contrasena_Hash")
                        .IsRequired()
                        .HasColumnType("varbinary(max)");

                    b.Property<byte[]>("Contrasena_Salt")
                        .IsRequired()
                        .HasColumnType("varbinary(max)");

                    b.Property<DateTime>("Creado_En")
                        .HasColumnType("datetime2");

                    b.Property<string>("Email")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.Property<int>("ID_Rol")
                        .HasColumnType("int");

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<int>("RolID_Rol")
                        .HasColumnType("int");

                    b.Property<string>("Telefono")
                        .HasColumnType("nvarchar(max)");

                    b.HasKey("ID_Usuario");

                    b.HasIndex("RolID_Rol");

                    b.ToTable("Usuarios");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Visita", b =>
                {
                    b.Property<int>("ID_Visita")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ID_Visita"));

                    b.Property<int>("AgenteID_Agente")
                        .HasColumnType("int");

                    b.Property<string>("Canal")
                        .HasColumnType("nvarchar(max)");

                    b.Property<int>("EstadoVisitaID_EstadoVisita")
                        .HasColumnType("int");

                    b.Property<DateTime>("Fin")
                        .HasColumnType("datetime2");

                    b.Property<int>("ID_Agente")
                        .HasColumnType("int");

                    b.Property<int>("ID_EstadoVisita")
                        .HasColumnType("int");

                    b.Property<int>("ID_Propiedad")
                        .HasColumnType("int");

                    b.Property<int?>("ID_UsuarioCliente")
                        .HasColumnType("int");

                    b.Property<DateTime>("Inicio")
                        .HasColumnType("datetime2");

                    b.Property<string>("Observaciones")
                        .HasColumnType("nvarchar(max)");

                    b.HasKey("ID_Visita");

                    b.HasIndex("AgenteID_Agente");

                    b.HasIndex("EstadoVisitaID_EstadoVisita");

                    b.HasIndex("ID_Propiedad");

                    b.HasIndex("ID_UsuarioCliente");

                    b.ToTable("Visitas");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Agente", b =>
                {
                    b.HasOne("MiHogarNuevo.Models.Usuario", "Usuario")
                        .WithOne("Agente")
                        .HasForeignKey("MiHogarNuevo.Models.Agente", "ID_Usuario")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Usuario");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Consulta", b =>
                {
                    b.HasOne("MiHogarNuevo.Models.Usuario", "Usuario")
                        .WithMany("Consultas")
                        .HasForeignKey("ID_Usuario")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.HasOne("MiHogarNuevo.Models.Propiedad", "Propiedad")
                        .WithMany("Consultas")
                        .HasForeignKey("PropiedadID_Propiedad")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Propiedad");

                    b.Navigation("Usuario");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Contrato", b =>
                {
                    b.HasOne("MiHogarNuevo.Models.EstadoContrato", "EstadoContrato")
                        .WithMany("Contratos")
                        .HasForeignKey("EstadoContratoID_EstadoContrato")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("MiHogarNuevo.Models.Usuario", "UsuarioCliente")
                        .WithMany("ContratosCliente")
                        .HasForeignKey("ID_UsuarioCliente")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("MiHogarNuevo.Models.Propiedad", "Propiedad")
                        .WithMany("Contratos")
                        .HasForeignKey("PropiedadID_Propiedad")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("MiHogarNuevo.Models.TipoContrato", "TipoContrato")
                        .WithMany("Contratos")
                        .HasForeignKey("TipoContratoID_TipoContrato")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("EstadoContrato");

                    b.Navigation("Propiedad");

                    b.Navigation("TipoContrato");

                    b.Navigation("UsuarioCliente");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.ContratoDocumento", b =>
                {
                    b.HasOne("MiHogarNuevo.Models.Contrato", "Contrato")
                        .WithMany("Documentos")
                        .HasForeignKey("ContratoID_Contrato")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Contrato");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Direccion", b =>
                {
                    b.HasOne("MiHogarNuevo.Models.Ubicacion", "Ubicacion")
                        .WithMany("Direcciones")
                        .HasForeignKey("UbicacionID_Ubicacion")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Ubicacion");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Favorito", b =>
                {
                    b.HasOne("MiHogarNuevo.Models.Propiedad", "Propiedad")
                        .WithMany("Favoritos")
                        .HasForeignKey("ID_Propiedad")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("MiHogarNuevo.Models.Usuario", "Usuario")
                        .WithMany("Favoritos")
                        .HasForeignKey("ID_Usuario")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Propiedad");

                    b.Navigation("Usuario");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Pago", b =>
                {
                    b.HasOne("MiHogarNuevo.Models.Contrato", "Contrato")
                        .WithMany("Pagos")
                        .HasForeignKey("ContratoID_Contrato")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("MiHogarNuevo.Models.EstadoPago", "EstadoPago")
                        .WithMany("Pagos")
                        .HasForeignKey("EstadoPagoID_EstadoPago")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("MiHogarNuevo.Models.MetodoPago", "MetodoPago")
                        .WithMany("Pagos")
                        .HasForeignKey("MetodoPagoID_MetodoPago")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Contrato");

                    b.Navigation("EstadoPago");

                    b.Navigation("MetodoPago");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.PagoEstado", b =>
                {
                    b.HasOne("MiHogarNuevo.Models.EstadoPago", "EstadoPago")
                        .WithMany("Historial")
                        .HasForeignKey("EstadoPagoID_EstadoPago")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("MiHogarNuevo.Models.Pago", "Pago")
                        .WithMany("HistorialEstados")
                        .HasForeignKey("ID_Pago")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("EstadoPago");

                    b.Navigation("Pago");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Propiedad", b =>
                {
                    b.HasOne("MiHogarNuevo.Models.Agente", "Agente")
                        .WithMany("Propiedades")
                        .HasForeignKey("AgenteID_Agente");

                    b.HasOne("MiHogarNuevo.Models.Direccion", "Direccion")
                        .WithMany("Propiedades")
                        .HasForeignKey("DireccionID_Direccion")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("MiHogarNuevo.Models.EstadoPropiedad", "EstadoPropiedad")
                        .WithMany("Propiedades")
                        .HasForeignKey("EstadoPropiedadID_EstadoPropiedad")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("MiHogarNuevo.Models.TipoPropiedad", "TipoPropiedad")
                        .WithMany("Propiedades")
                        .HasForeignKey("TipoPropiedadID_TipoPropiedad")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("MiHogarNuevo.Models.Usuario", "UsuarioCreador")
                        .WithMany("PropiedadesCreadas")
                        .HasForeignKey("UsuarioCreadorID_Usuario")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Agente");

                    b.Navigation("Direccion");

                    b.Navigation("EstadoPropiedad");

                    b.Navigation("TipoPropiedad");

                    b.Navigation("UsuarioCreador");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.PropiedadAmenidad", b =>
                {
                    b.HasOne("MiHogarNuevo.Models.Amenidad", "Amenidad")
                        .WithMany("Propiedades")
                        .HasForeignKey("ID_Amenidad")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("MiHogarNuevo.Models.Propiedad", "Propiedad")
                        .WithMany("Amenidades")
                        .HasForeignKey("ID_Propiedad")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Amenidad");

                    b.Navigation("Propiedad");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.PropiedadImagen", b =>
                {
                    b.HasOne("MiHogarNuevo.Models.Propiedad", "Propiedad")
                        .WithMany("Imagenes")
                        .HasForeignKey("PropiedadID_Propiedad")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Propiedad");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Usuario", b =>
                {
                    b.HasOne("MiHogarNuevo.Models.Rol", "Rol")
                        .WithMany("Usuarios")
                        .HasForeignKey("RolID_Rol")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Rol");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Visita", b =>
                {
                    b.HasOne("MiHogarNuevo.Models.Agente", "Agente")
                        .WithMany("Visitas")
                        .HasForeignKey("AgenteID_Agente")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("MiHogarNuevo.Models.EstadoVisita", "EstadoVisita")
                        .WithMany("Visitas")
                        .HasForeignKey("EstadoVisitaID_EstadoVisita")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("MiHogarNuevo.Models.Propiedad", "Propiedad")
                        .WithMany("Visitas")
                        .HasForeignKey("ID_Propiedad")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("MiHogarNuevo.Models.Usuario", "UsuarioCliente")
                        .WithMany("VisitasCliente")
                        .HasForeignKey("ID_UsuarioCliente")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.Navigation("Agente");

                    b.Navigation("EstadoVisita");

                    b.Navigation("Propiedad");

                    b.Navigation("UsuarioCliente");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Agente", b =>
                {
                    b.Navigation("Propiedades");

                    b.Navigation("Visitas");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Amenidad", b =>
                {
                    b.Navigation("Propiedades");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Contrato", b =>
                {
                    b.Navigation("Documentos");

                    b.Navigation("Pagos");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Direccion", b =>
                {
                    b.Navigation("Propiedades");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.EstadoContrato", b =>
                {
                    b.Navigation("Contratos");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.EstadoPago", b =>
                {
                    b.Navigation("Historial");

                    b.Navigation("Pagos");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.EstadoPropiedad", b =>
                {
                    b.Navigation("Propiedades");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.EstadoVisita", b =>
                {
                    b.Navigation("Visitas");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.MetodoPago", b =>
                {
                    b.Navigation("Pagos");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Pago", b =>
                {
                    b.Navigation("HistorialEstados");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Propiedad", b =>
                {
                    b.Navigation("Amenidades");

                    b.Navigation("Consultas");

                    b.Navigation("Contratos");

                    b.Navigation("Favoritos");

                    b.Navigation("Imagenes");

                    b.Navigation("Visitas");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Rol", b =>
                {
                    b.Navigation("Usuarios");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.TipoContrato", b =>
                {
                    b.Navigation("Contratos");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.TipoPropiedad", b =>
                {
                    b.Navigation("Propiedades");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Ubicacion", b =>
                {
                    b.Navigation("Direcciones");
                });

            modelBuilder.Entity("MiHogarNuevo.Models.Usuario", b =>
                {
                    b.Navigation("Agente");

                    b.Navigation("Consultas");

                    b.Navigation("ContratosCliente");

                    b.Navigation("Favoritos");

                    b.Navigation("PropiedadesCreadas");

                    b.Navigation("VisitasCliente");
                });
#pragma warning restore 612, 618
        }
    }
}
