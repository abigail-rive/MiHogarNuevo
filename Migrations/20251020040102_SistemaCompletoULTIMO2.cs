// Migrations/20251020040102_SistemaCompletoULTIMO2.cs
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiHogarNuevo.Migrations
{
    /// <inheritdoc />
    public partial class SistemaCompletoULTIMO2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Amenidades",
                columns: table => new
                {
                    ID_Amenidad = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Amenidades", x => x.ID_Amenidad);
                });

            migrationBuilder.CreateTable(
                name: "EstadosContrato",
                columns: table => new
                {
                    ID_EstadoContrato = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosContrato", x => x.ID_EstadoContrato);
                });

            migrationBuilder.CreateTable(
                name: "EstadosPago",
                columns: table => new
                {
                    ID_EstadoPago = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosPago", x => x.ID_EstadoPago);
                });

            migrationBuilder.CreateTable(
                name: "EstadosPropiedad",
                columns: table => new
                {
                    ID_EstadoPropiedad = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosPropiedad", x => x.ID_EstadoPropiedad);
                });

            migrationBuilder.CreateTable(
                name: "EstadosVisita",
                columns: table => new
                {
                    ID_EstadoVisita = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosVisita", x => x.ID_EstadoVisita);
                });

            migrationBuilder.CreateTable(
                name: "MetodosPago",
                columns: table => new
                {
                    ID_MetodoPago = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MetodosPago", x => x.ID_MetodoPago);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    ID_Rol = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.ID_Rol);
                });

            migrationBuilder.CreateTable(
                name: "TiposContrato",
                columns: table => new
                {
                    ID_TipoContrato = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposContrato", x => x.ID_TipoContrato);
                });

            migrationBuilder.CreateTable(
                name: "TiposPropiedad",
                columns: table => new
                {
                    ID_TipoPropiedad = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposPropiedad", x => x.ID_TipoPropiedad);
                });

            migrationBuilder.CreateTable(
                name: "Ubicaciones",
                columns: table => new
                {
                    ID_Ubicacion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Pais = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Departamento = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Municipio = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Colonia = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ubicaciones", x => x.ID_Ubicacion);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    ID_Usuario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_Rol = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Apellido = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Contrasena_Hash = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    Contrasena_Salt = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    Creado_En = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Actualizado_En = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RolID_Rol = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.ID_Usuario);
                    table.ForeignKey(
                        name: "FK_Usuarios_Roles_RolID_Rol",
                        column: x => x.RolID_Rol,
                        principalTable: "Roles",
                        principalColumn: "ID_Rol",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Direcciones",
                columns: table => new
                {
                    ID_Direccion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_Ubicacion = table.Column<int>(type: "int", nullable: false),
                    Linea1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Linea2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Codigo_Postal = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Lat = table.Column<decimal>(type: "decimal(10,7)", precision: 10, scale: 7, nullable: true),
                    Lng = table.Column<decimal>(type: "decimal(10,7)", precision: 10, scale: 7, nullable: true),
                    UbicacionID_Ubicacion = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Direcciones", x => x.ID_Direccion);
                    table.ForeignKey(
                        name: "FK_Direcciones_Ubicaciones_UbicacionID_Ubicacion",
                        column: x => x.UbicacionID_Ubicacion,
                        principalTable: "Ubicaciones",
                        principalColumn: "ID_Ubicacion",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Agentes",
                columns: table => new
                {
                    ID_Agente = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Licencia = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Fecha_Registro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Nota = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ID_Usuario = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Agentes", x => x.ID_Agente);
                    table.ForeignKey(
                        name: "FK_Agentes_Usuarios_ID_Usuario",
                        column: x => x.ID_Usuario,
                        principalTable: "Usuarios",
                        principalColumn: "ID_Usuario",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Propiedades",
                columns: table => new
                {
                    ID_Propiedad = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titulo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Precio = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Moneda = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Area = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    Numero_Habitaciones = table.Column<byte>(type: "tinyint", nullable: true),
                    Numero_Banos = table.Column<byte>(type: "tinyint", nullable: true),
                    Parqueos = table.Column<byte>(type: "tinyint", nullable: true),
                    Fecha_Construccion = table.Column<short>(type: "smallint", nullable: true),
                    ID_TipoPropiedad = table.Column<int>(type: "int", nullable: false),
                    ID_EstadoPropiedad = table.Column<int>(type: "int", nullable: false),
                    ID_Direccion = table.Column<int>(type: "int", nullable: false),
                    Creado_Por = table.Column<int>(type: "int", nullable: false),
                    ID_Agente = table.Column<int>(type: "int", nullable: true),
                    Publicada_En = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Creado_En = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Actualizado_En = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TipoPropiedadID_TipoPropiedad = table.Column<int>(type: "int", nullable: false),
                    EstadoPropiedadID_EstadoPropiedad = table.Column<int>(type: "int", nullable: false),
                    DireccionID_Direccion = table.Column<int>(type: "int", nullable: false),
                    UsuarioCreadorID_Usuario = table.Column<int>(type: "int", nullable: false),
                    AgenteID_Agente = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Propiedades", x => x.ID_Propiedad);
                    table.ForeignKey(
                        name: "FK_Propiedades_Agentes_AgenteID_Agente",
                        column: x => x.AgenteID_Agente,
                        principalTable: "Agentes",
                        principalColumn: "ID_Agente");
                    table.ForeignKey(
                        name: "FK_Propiedades_Direcciones_DireccionID_Direccion",
                        column: x => x.DireccionID_Direccion,
                        principalTable: "Direcciones",
                        principalColumn: "ID_Direccion",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Propiedades_EstadosPropiedad_EstadoPropiedadID_EstadoPropiedad",
                        column: x => x.EstadoPropiedadID_EstadoPropiedad,
                        principalTable: "EstadosPropiedad",
                        principalColumn: "ID_EstadoPropiedad",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Propiedades_TiposPropiedad_TipoPropiedadID_TipoPropiedad",
                        column: x => x.TipoPropiedadID_TipoPropiedad,
                        principalTable: "TiposPropiedad",
                        principalColumn: "ID_TipoPropiedad",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Propiedades_Usuarios_UsuarioCreadorID_Usuario",
                        column: x => x.UsuarioCreadorID_Usuario,
                        principalTable: "Usuarios",
                        principalColumn: "ID_Usuario",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Consultas",
                columns: table => new
                {
                    ID_Consulta = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_Propiedad = table.Column<int>(type: "int", nullable: false),
                    ID_Usuario = table.Column<int>(type: "int", nullable: true),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Telefono = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Mensaje = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fuente = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PropiedadID_Propiedad = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consultas", x => x.ID_Consulta);
                    table.ForeignKey(
                        name: "FK_Consultas_Propiedades_PropiedadID_Propiedad",
                        column: x => x.PropiedadID_Propiedad,
                        principalTable: "Propiedades",
                        principalColumn: "ID_Propiedad",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Consultas_Usuarios_ID_Usuario",
                        column: x => x.ID_Usuario,
                        principalTable: "Usuarios",
                        principalColumn: "ID_Usuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Contratos",
                columns: table => new
                {
                    ID_Contrato = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_Propiedad = table.Column<int>(type: "int", nullable: false),
                    ID_UsuarioCliente = table.Column<int>(type: "int", nullable: false),
                    ID_TipoContrato = table.Column<int>(type: "int", nullable: false),
                    ID_EstadoContrato = table.Column<int>(type: "int", nullable: false),
                    Fecha_Inicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Fecha_Fin = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Precio_Final = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Precio_Mensual = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Deposito = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Nota = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Creado_En = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PropiedadID_Propiedad = table.Column<int>(type: "int", nullable: false),
                    TipoContratoID_TipoContrato = table.Column<int>(type: "int", nullable: false),
                    EstadoContratoID_EstadoContrato = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contratos", x => x.ID_Contrato);
                    table.ForeignKey(
                        name: "FK_Contratos_EstadosContrato_EstadoContratoID_EstadoContrato",
                        column: x => x.EstadoContratoID_EstadoContrato,
                        principalTable: "EstadosContrato",
                        principalColumn: "ID_EstadoContrato",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Contratos_Propiedades_PropiedadID_Propiedad",
                        column: x => x.PropiedadID_Propiedad,
                        principalTable: "Propiedades",
                        principalColumn: "ID_Propiedad",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Contratos_TiposContrato_TipoContratoID_TipoContrato",
                        column: x => x.TipoContratoID_TipoContrato,
                        principalTable: "TiposContrato",
                        principalColumn: "ID_TipoContrato",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Contratos_Usuarios_ID_UsuarioCliente",
                        column: x => x.ID_UsuarioCliente,
                        principalTable: "Usuarios",
                        principalColumn: "ID_Usuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Favoritos",
                columns: table => new
                {
                    ID_Usuario = table.Column<int>(type: "int", nullable: false),
                    ID_Propiedad = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favoritos", x => new { x.ID_Usuario, x.ID_Propiedad });
                    table.ForeignKey(
                        name: "FK_Favoritos_Propiedades_ID_Propiedad",
                        column: x => x.ID_Propiedad,
                        principalTable: "Propiedades",
                        principalColumn: "ID_Propiedad",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Favoritos_Usuarios_ID_Usuario",
                        column: x => x.ID_Usuario,
                        principalTable: "Usuarios",
                        principalColumn: "ID_Usuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PropiedadAmenidades",
                columns: table => new
                {
                    ID_Propiedad = table.Column<int>(type: "int", nullable: false),
                    ID_Amenidad = table.Column<int>(type: "int", nullable: false),
                    Valor = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropiedadAmenidades", x => new { x.ID_Propiedad, x.ID_Amenidad });
                    table.ForeignKey(
                        name: "FK_PropiedadAmenidades_Amenidades_ID_Amenidad",
                        column: x => x.ID_Amenidad,
                        principalTable: "Amenidades",
                        principalColumn: "ID_Amenidad",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PropiedadAmenidades_Propiedades_ID_Propiedad",
                        column: x => x.ID_Propiedad,
                        principalTable: "Propiedades",
                        principalColumn: "ID_Propiedad",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PropiedadImagenes",
                columns: table => new
                {
                    ID_Imagen = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_Propiedad = table.Column<int>(type: "int", nullable: false),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Es_Portada = table.Column<bool>(type: "bit", nullable: false),
                    Orden = table.Column<short>(type: "smallint", nullable: false),
                    PropiedadID_Propiedad = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropiedadImagenes", x => x.ID_Imagen);
                    table.ForeignKey(
                        name: "FK_PropiedadImagenes_Propiedades_PropiedadID_Propiedad",
                        column: x => x.PropiedadID_Propiedad,
                        principalTable: "Propiedades",
                        principalColumn: "ID_Propiedad",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Visitas",
                columns: table => new
                {
                    ID_Visita = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_Propiedad = table.Column<int>(type: "int", nullable: false),
                    ID_UsuarioCliente = table.Column<int>(type: "int", nullable: true),
                    ID_Agente = table.Column<int>(type: "int", nullable: false),
                    ID_EstadoVisita = table.Column<int>(type: "int", nullable: false),
                    Inicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Fin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Canal = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Observaciones = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AgenteID_Agente = table.Column<int>(type: "int", nullable: false),
                    EstadoVisitaID_EstadoVisita = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Visitas", x => x.ID_Visita);
                    table.ForeignKey(
                        name: "FK_Visitas_Agentes_AgenteID_Agente",
                        column: x => x.AgenteID_Agente,
                        principalTable: "Agentes",
                        principalColumn: "ID_Agente",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Visitas_EstadosVisita_EstadoVisitaID_EstadoVisita",
                        column: x => x.EstadoVisitaID_EstadoVisita,
                        principalTable: "EstadosVisita",
                        principalColumn: "ID_EstadoVisita",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Visitas_Propiedades_ID_Propiedad",
                        column: x => x.ID_Propiedad,
                        principalTable: "Propiedades",
                        principalColumn: "ID_Propiedad",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Visitas_Usuarios_ID_UsuarioCliente",
                        column: x => x.ID_UsuarioCliente,
                        principalTable: "Usuarios",
                        principalColumn: "ID_Usuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ContratoDocumentos",
                columns: table => new
                {
                    ID_Documento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_Contrato = table.Column<int>(type: "int", nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Subido_En = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ContratoID_Contrato = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContratoDocumentos", x => x.ID_Documento);
                    table.ForeignKey(
                        name: "FK_ContratoDocumentos_Contratos_ContratoID_Contrato",
                        column: x => x.ContratoID_Contrato,
                        principalTable: "Contratos",
                        principalColumn: "ID_Contrato",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pagos",
                columns: table => new
                {
                    ID_Pago = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_Contrato = table.Column<int>(type: "int", nullable: false),
                    ID_MetodoPago = table.Column<int>(type: "int", nullable: false),
                    ID_EstadoPago = table.Column<int>(type: "int", nullable: false),
                    Fecha_Pago = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Monto = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Moneda = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Referencia_Externa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Nota = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContratoID_Contrato = table.Column<int>(type: "int", nullable: false),
                    MetodoPagoID_MetodoPago = table.Column<int>(type: "int", nullable: false),
                    EstadoPagoID_EstadoPago = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pagos", x => x.ID_Pago);
                    table.ForeignKey(
                        name: "FK_Pagos_Contratos_ContratoID_Contrato",
                        column: x => x.ContratoID_Contrato,
                        principalTable: "Contratos",
                        principalColumn: "ID_Contrato",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Pagos_EstadosPago_EstadoPagoID_EstadoPago",
                        column: x => x.EstadoPagoID_EstadoPago,
                        principalTable: "EstadosPago",
                        principalColumn: "ID_EstadoPago",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Pagos_MetodosPago_MetodoPagoID_MetodoPago",
                        column: x => x.MetodoPagoID_MetodoPago,
                        principalTable: "MetodosPago",
                        principalColumn: "ID_MetodoPago",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PagoEstados",
                columns: table => new
                {
                    ID_PagoEstado = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_Pago = table.Column<int>(type: "int", nullable: false),
                    ID_EstadoPago = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Nota = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EstadoPagoID_EstadoPago = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PagoEstados", x => x.ID_PagoEstado);
                    table.ForeignKey(
                        name: "FK_PagoEstados_EstadosPago_EstadoPagoID_EstadoPago",
                        column: x => x.EstadoPagoID_EstadoPago,
                        principalTable: "EstadosPago",
                        principalColumn: "ID_EstadoPago",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PagoEstados_Pagos_ID_Pago",
                        column: x => x.ID_Pago,
                        principalTable: "Pagos",
                        principalColumn: "ID_Pago",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Agentes_ID_Usuario",
                table: "Agentes",
                column: "ID_Usuario",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Consultas_ID_Usuario",
                table: "Consultas",
                column: "ID_Usuario");

            migrationBuilder.CreateIndex(
                name: "IX_Consultas_PropiedadID_Propiedad",
                table: "Consultas",
                column: "PropiedadID_Propiedad");

            migrationBuilder.CreateIndex(
                name: "IX_ContratoDocumentos_ContratoID_Contrato",
                table: "ContratoDocumentos",
                column: "ContratoID_Contrato");

            migrationBuilder.CreateIndex(
                name: "IX_Contratos_EstadoContratoID_EstadoContrato",
                table: "Contratos",
                column: "EstadoContratoID_EstadoContrato");

            migrationBuilder.CreateIndex(
                name: "IX_Contratos_ID_UsuarioCliente",
                table: "Contratos",
                column: "ID_UsuarioCliente");

            migrationBuilder.CreateIndex(
                name: "IX_Contratos_PropiedadID_Propiedad",
                table: "Contratos",
                column: "PropiedadID_Propiedad");

            migrationBuilder.CreateIndex(
                name: "IX_Contratos_TipoContratoID_TipoContrato",
                table: "Contratos",
                column: "TipoContratoID_TipoContrato");

            migrationBuilder.CreateIndex(
                name: "IX_Direcciones_UbicacionID_Ubicacion",
                table: "Direcciones",
                column: "UbicacionID_Ubicacion");

            migrationBuilder.CreateIndex(
                name: "IX_Favoritos_ID_Propiedad",
                table: "Favoritos",
                column: "ID_Propiedad");

            migrationBuilder.CreateIndex(
                name: "IX_PagoEstados_EstadoPagoID_EstadoPago",
                table: "PagoEstados",
                column: "EstadoPagoID_EstadoPago");

            migrationBuilder.CreateIndex(
                name: "IX_PagoEstados_ID_Pago",
                table: "PagoEstados",
                column: "ID_Pago");

            migrationBuilder.CreateIndex(
                name: "IX_Pagos_ContratoID_Contrato",
                table: "Pagos",
                column: "ContratoID_Contrato");

            migrationBuilder.CreateIndex(
                name: "IX_Pagos_EstadoPagoID_EstadoPago",
                table: "Pagos",
                column: "EstadoPagoID_EstadoPago");

            migrationBuilder.CreateIndex(
                name: "IX_Pagos_MetodoPagoID_MetodoPago",
                table: "Pagos",
                column: "MetodoPagoID_MetodoPago");

            migrationBuilder.CreateIndex(
                name: "IX_PropiedadAmenidades_ID_Amenidad",
                table: "PropiedadAmenidades",
                column: "ID_Amenidad");

            migrationBuilder.CreateIndex(
                name: "IX_Propiedades_AgenteID_Agente",
                table: "Propiedades",
                column: "AgenteID_Agente");

            migrationBuilder.CreateIndex(
                name: "IX_Propiedades_DireccionID_Direccion",
                table: "Propiedades",
                column: "DireccionID_Direccion");

            migrationBuilder.CreateIndex(
                name: "IX_Propiedades_EstadoPropiedadID_EstadoPropiedad",
                table: "Propiedades",
                column: "EstadoPropiedadID_EstadoPropiedad");

            migrationBuilder.CreateIndex(
                name: "IX_Propiedades_TipoPropiedadID_TipoPropiedad",
                table: "Propiedades",
                column: "TipoPropiedadID_TipoPropiedad");

            migrationBuilder.CreateIndex(
                name: "IX_Propiedades_UsuarioCreadorID_Usuario",
                table: "Propiedades",
                column: "UsuarioCreadorID_Usuario");

            migrationBuilder.CreateIndex(
                name: "IX_PropiedadImagenes_PropiedadID_Propiedad",
                table: "PropiedadImagenes",
                column: "PropiedadID_Propiedad");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_RolID_Rol",
                table: "Usuarios",
                column: "RolID_Rol");

            migrationBuilder.CreateIndex(
                name: "IX_Visitas_AgenteID_Agente",
                table: "Visitas",
                column: "AgenteID_Agente");

            migrationBuilder.CreateIndex(
                name: "IX_Visitas_EstadoVisitaID_EstadoVisita",
                table: "Visitas",
                column: "EstadoVisitaID_EstadoVisita");

            migrationBuilder.CreateIndex(
                name: "IX_Visitas_ID_Propiedad",
                table: "Visitas",
                column: "ID_Propiedad");

            migrationBuilder.CreateIndex(
                name: "IX_Visitas_ID_UsuarioCliente",
                table: "Visitas",
                column: "ID_UsuarioCliente");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Consultas");

            migrationBuilder.DropTable(
                name: "ContratoDocumentos");

            migrationBuilder.DropTable(
                name: "Favoritos");

            migrationBuilder.DropTable(
                name: "PagoEstados");

            migrationBuilder.DropTable(
                name: "PropiedadAmenidades");

            migrationBuilder.DropTable(
                name: "PropiedadImagenes");

            migrationBuilder.DropTable(
                name: "Visitas");

            migrationBuilder.DropTable(
                name: "Pagos");

            migrationBuilder.DropTable(
                name: "Amenidades");

            migrationBuilder.DropTable(
                name: "EstadosVisita");

            migrationBuilder.DropTable(
                name: "Contratos");

            migrationBuilder.DropTable(
                name: "EstadosPago");

            migrationBuilder.DropTable(
                name: "MetodosPago");

            migrationBuilder.DropTable(
                name: "EstadosContrato");

            migrationBuilder.DropTable(
                name: "Propiedades");

            migrationBuilder.DropTable(
                name: "TiposContrato");

            migrationBuilder.DropTable(
                name: "Agentes");

            migrationBuilder.DropTable(
                name: "Direcciones");

            migrationBuilder.DropTable(
                name: "EstadosPropiedad");

            migrationBuilder.DropTable(
                name: "TiposPropiedad");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Ubicaciones");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
