namespace Biju2026.Shared.DTO
{
    // Respuesta de api/Auth/me, login y logout: quién está usando el sistema (si es que hay alguien).
    public class SesionDTO
    {
        public bool Autenticado { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;

        public bool EsAdmin => Rol == Roles.Admin;
    }
}
