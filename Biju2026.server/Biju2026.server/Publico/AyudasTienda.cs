namespace Biju2026.server.Publico
{
    public static class AyudasTienda
    {
        public const string ImagenPorDefecto = "/img/logo.png";

        // Las fotos se guardan como "img/productos/anillo.jpg" (dentro del sitio) o como un enlace completo
        public static string UrlImagen(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return ImagenPorDefecto;

            url = url.Trim();

            if (url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                return url;

            if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
                return ImagenPorDefecto;

            return "/" + url.TrimStart('/');
        }

        // Solo los números, para armar el enlace de WhatsApp
        public static string SoloDigitos(string? texto)
        {
            return new string((texto ?? string.Empty).Where(char.IsDigit).ToArray());
        }
    }
}
