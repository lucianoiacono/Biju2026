using Microsoft.JSInterop;

namespace Biju2026WA.Cliente
{
    /// <summary>
    /// Lee el límite de "stock bajo" que se configura en la pantalla de Productos
    /// (se guarda en el navegador, con la misma clave que usa esa pantalla).
    /// </summary>
    public static class UmbralStock
    {
        public const string Clave = "biju2026.limiteStockBajo";
        public const int PorDefecto = 5;

        public static async Task<int> Leer(IJSRuntime js)
        {
            try
            {
                var guardado = await js.InvokeAsync<string?>("localStorage.getItem", Clave);
                if (int.TryParse(guardado, out var valor) && valor >= 1)
                {
                    return valor;
                }
            }
            catch (JSException)
            {
                // Si el navegador no deja leer el almacenamiento, se usa el valor por defecto.
            }

            return PorDefecto;
        }
    }
}
