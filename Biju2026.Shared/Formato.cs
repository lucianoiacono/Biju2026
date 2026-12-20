using System.Globalization;

namespace Biju2026.Shared
{
    /// <summary>
    /// Formato de números y montos a la argentina: $15.000,00
    /// Se usa solo para mostrar. No depende del idioma del navegador ni de los datos de
    /// idioma instalados, y no cambia la cultura global (los campos numéricos de HTML
    /// siguen necesitando el punto decimal internamente).
    /// </summary>
    public static class Formato
    {
        public static readonly NumberFormatInfo Arg = new NumberFormatInfo
        {
            NumberDecimalSeparator = ",",
            NumberGroupSeparator = ".",
            NumberGroupSizes = new[] { 3 },
            NumberDecimalDigits = 2
        };

        public static string Moneda(decimal monto)
        {
            return "$" + monto.ToString("N2", Arg);
        }
    }
}
