namespace Biju2026.Shared.DTO
{
    // Datos completos de un cliente, para la pantalla Clientes
    public class ClienteCompletoDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Celular { get; set; } = string.Empty;
        public string Mail { get; set; } = string.Empty;
        public string Nota { get; set; } = string.Empty;
    }
}
