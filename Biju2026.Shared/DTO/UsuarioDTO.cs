namespace Biju2026.Shared.DTO
{
    // Lo que se muestra de un usuario en la pantalla Usuarios (nunca la contraseña)
    public class UsuarioDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public string WhatsApp { get; set; } = string.Empty;
    }

    public class WhatsAppDTO
    {
        public string WhatsApp { get; set; } = string.Empty;
    }

    public class UsuarioCrearDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public string Contrasenia { get; set; } = string.Empty;
    }

    public class ContraseniaDTO
    {
        public string Contrasenia { get; set; } = string.Empty;
    }
}
