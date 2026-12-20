namespace Biju2026.Shared
{
    /// <summary>
    /// Hora de Argentina, sin importar en qué zona horaria esté el servidor.
    /// Un hosting en la nube suele estar en UTC, y con DateTime.Now las ventas
    /// quedarían guardadas 3 horas corridas. Argentina no usa horario de verano,
    /// así que alcanza con restar 3 horas a la hora UTC.
    /// </summary>
    public static class HoraArgentina
    {
        private static readonly TimeSpan Desfase = TimeSpan.FromHours(-3);

        public static DateTime Ahora()
        {
            return DateTime.UtcNow + Desfase;
        }
    }
}
