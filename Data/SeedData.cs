// Data/SeedData.cs//
using MiHogarNuevo.Models;

namespace MiHogarNuevo.Data
{
    public static class SeedData
    {
        public static void Initialize(MiHogarContext context)
        {
            if (context.TiposPropiedad.Any()) return;

            // 1. TIPOS PROPIEDAD
            context.TiposPropiedad.AddRange(
                new TipoPropiedad { Nombre = "Casa", Descripcion = "Casa familiar" },
                new TipoPropiedad { Nombre = "Departamento", Descripcion = "Depto moderno" },
                new TipoPropiedad { Nombre = "Terreno", Descripcion = "Terreno libre" }
            );

            // 2. ESTADOS PROPIEDAD
            context.EstadosPropiedad.AddRange(
                new EstadoPropiedad { Nombre = "Disponible" },
                new EstadoPropiedad { Nombre = "Reservada" },
                new EstadoPropiedad { Nombre = "Vendida" }
            );

            context.SaveChanges(); // Guardar tipos y estados primero

            // 3. ROLES
            var adminRole = new Rol { Nombre = "Admin", Descripcion = "Administrador" };
            var agenteRole = new Rol { Nombre = "Agente", Descripcion = "Vendedor" };
            var clienteRole = new Rol { Nombre = "Cliente", Descripcion = "Comprador" };
            context.Roles.AddRange(adminRole, agenteRole, clienteRole);
            context.SaveChanges(); // Guardar roles

            // 4. ADMIN USUARIO
            var admin = new Usuario
            {
                ID_Rol = adminRole.ID_Rol, // ID del rol "Admin" recién creado
                Nombre = "Admin",
                Apellido = "Sistema",
                Email = "admin@mihogar.com",
                Telefono = "555-0001",
                Contrasena_Hash = Convert.FromBase64String("YWRtaW4xMjM="), // admin123
                Contrasena_Salt = new byte[16],
                Activo = true,
                Creado_En = DateTime.Now
            };
            context.Usuarios.Add(admin);
            context.SaveChanges(); // Guardar usuario

            // 5. UBICACIONES Y DIRECCIONES
            var ubic1 = new Ubicacion { Pais = "México", Departamento = "CDMX", Municipio = "Benito Juárez", Colonia = "Narvarte" };
            var ubic2 = new Ubicacion { Pais = "México", Departamento = "CDMX", Municipio = "Cuauhtémoc", Colonia = "Roma" };
            context.Ubicaciones.AddRange(ubic1, ubic2);
            context.SaveChanges(); // Guardar ubicaciones

            var dir1 = new Direccion { ID_Ubicacion = ubic1.ID_Ubicacion, Linea1 = "Siempre Viva 123" };
            var dir2 = new Direccion { ID_Ubicacion = ubic2.ID_Ubicacion, Linea1 = "Insurgentes 456" };
            context.Direcciones.AddRange(dir1, dir2);
            context.SaveChanges(); // Guardar direcciones

            // 6. PROPIEDADES CON FOTOS
            context.Propiedades.AddRange(
                new Propiedad
                {
                    Titulo = "🏠 Casa Familiar Moderna",
                    Descripcion = "3 recámaras, jardín, 2 baños",
                    Precio = 650000,
                    Moneda = "MXN",
                    Area = 180,
                    Numero_Habitaciones = 3,
                    Numero_Banos = 2,
                    Parqueos = 2,
                    Fecha_Construccion = 2020,
                    ID_TipoPropiedad = 1,
                    ID_EstadoPropiedad = 1,
                    ID_Direccion = dir1.ID_Direccion,
                    Creado_Por = admin.ID_Usuario,
                    Creado_En = DateTime.Now,
                    RutaImagen = "/images/propiedades/casa1.jpg"
                },
                new Propiedad
                {
                    Titulo = "🏢 Depto Centro",
                    Descripcion = "1 recámara, amueblado, vista panorámica",
                    Precio = 350000,
                    Moneda = "MXN",
                    Area = 65,
                    Numero_Habitaciones = 1,
                    Numero_Banos = 1,
                    Parqueos = 1,
                    Fecha_Construccion = 2018,
                    ID_TipoPropiedad = 2,
                    ID_EstadoPropiedad = 1,
                    ID_Direccion = dir2.ID_Direccion,
                    Creado_Por = admin.ID_Usuario,
                    Creado_En = DateTime.Now,
                    RutaImagen = "/images/propiedades/casa2.jpg"
                }
            );
            context.SaveChanges(); // Guardar propiedades
        }
    }
}