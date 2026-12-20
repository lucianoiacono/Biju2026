using Biju2026.BD.Datos;
using Biju2026.BD.Datos.Entity;
using Biju2026.Repositorio;
using Biju2026.Shared;
using Microsoft.EntityFrameworkCore;

namespace Biju2026.server.Seguridad
{
    /// <summary>
    /// Deja la tabla de usuarios lista y segura cada vez que arranca el servidor:
    ///  1. Ninguna contraseña puede quedar guardada en texto plano: las que lo estén se inhabilitan.
    ///  2. Si en la configuración están Admin:Nombre y Admin:Contrasenia, crea ese usuario
    ///     (o le cambia la contraseña si ya existe). Así la contraseña nunca está escrita en el código.
    /// </summary>
    public static class UsuarioInicial
    {
        private const int LargoMinimoContrasenia = 8;
        private const int LargoMaximoNombre = 50;

        public static async Task Asegurar(AppDbContext db, IConfiguration configuracion, ILogger logger)
        {
            try
            {
                // 1. Contraseñas viejas en texto plano: se reemplazan por un hash de un valor al azar
                //    que nadie conoce, para que no se pueda entrar con ellas.
                var sinProteger = await db.Usuarios
                    .Where(u => !u.Contrasenia.StartsWith(HashContrasenia.Prefijo))
                    .ToListAsync();

                foreach (var usuario in sinProteger)
                {
                    usuario.Contrasenia = HashContrasenia.Crear(Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N"));
                    logger.LogWarning(
                        "La contraseña del usuario '{Nombre}' estaba guardada sin proteger y quedó inhabilitada.",
                        usuario.Nombre);
                }

                // Usuarios anteriores a los roles: quedan como vendedoras
                foreach (var sinRol in await db.Usuarios.Where(u => u.Rol == null || u.Rol == "").ToListAsync())
                    sinRol.Rol = Roles.Vendedora;

                // 2. Usuario administrador definido por configuración
                var nombre = configuracion["Admin:Nombre"]?.Trim();
                var contrasenia = configuracion["Admin:Contrasenia"];

                if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrEmpty(contrasenia))
                {
                    logger.LogWarning(
                        "No hay un usuario administrador configurado (Admin:Nombre y Admin:Contrasenia). " +
                        "Si todavía no existe ningún usuario con contraseña, nadie va a poder iniciar sesión.");
                }
                else if (nombre.Length > LargoMaximoNombre)
                {
                    logger.LogError("Admin:Nombre es demasiado largo (máximo {Maximo} caracteres).", LargoMaximoNombre);
                }
                else if (contrasenia.Length < LargoMinimoContrasenia)
                {
                    logger.LogError("Admin:Contrasenia es demasiado corta (mínimo {Minimo} caracteres).", LargoMinimoContrasenia);
                }
                else
                {
                    var admin = await db.Usuarios.FirstOrDefaultAsync(u => u.Nombre == nombre);

                    if (admin == null)
                    {
                        db.Usuarios.Add(new Usuario { Nombre = nombre, Contrasenia = HashContrasenia.Crear(contrasenia), Rol = Roles.Admin });
                        logger.LogInformation("Se creó el usuario '{Nombre}'.", nombre);
                    }
                    else
                    {
                        if (admin.Rol != Roles.Admin)
                            admin.Rol = Roles.Admin;

                        if (!HashContrasenia.Verificar(contrasenia, admin.Contrasenia))
                        {
                            admin.Contrasenia = HashContrasenia.Crear(contrasenia);
                            logger.LogInformation("Se actualizó la contraseña del usuario '{Nombre}'.", nombre);
                        }
                    }
                }

                await db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "No se pudo preparar la tabla de usuarios. Revisá la conexión a la base de datos.");
            }
        }
    }
}
