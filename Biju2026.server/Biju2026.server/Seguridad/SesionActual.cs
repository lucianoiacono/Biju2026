using System.Security.Claims;
using Biju2026.Shared;

namespace Biju2026.server.Seguridad
{
    // Datos de quien hizo el pedido, tomados de la cookie de sesión (no de lo que mande el navegador)
    public static class SesionActual
    {
        public static int? UsuarioId(this ClaimsPrincipal usuario)
        {
            var valor = usuario.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(valor, out var id) ? id : null;
        }

        public static bool EsAdmin(this ClaimsPrincipal usuario)
        {
            return usuario.IsInRole(Roles.Admin);
        }

        // Admin: null (ve todo). Vendedora: su propio id (ve solo lo suyo).
        public static int? FiltroDeUsuario(this ClaimsPrincipal usuario)
        {
            return usuario.EsAdmin() ? null : usuario.UsuarioId();
        }
    }
}
