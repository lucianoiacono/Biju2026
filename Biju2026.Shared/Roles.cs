namespace Biju2026.Shared
{
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Vendedora = "Vendedora";

        public static bool EsValido(string? rol) => rol == Admin || rol == Vendedora;
    }
}
