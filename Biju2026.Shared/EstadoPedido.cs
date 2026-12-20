namespace Biju2026.Shared
{
    public static class EstadoPedido
    {
        public const string Nuevo = "Nuevo";
        public const string Confirmado = "Confirmado";
        public const string Entregado = "Entregado";
        public const string Cancelado = "Cancelado";

        public static bool EsValido(string? estado)
        {
            return estado == Nuevo || estado == Confirmado || estado == Entregado || estado == Cancelado;
        }
    }
}
