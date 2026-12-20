using System.Security.Cryptography;

namespace Biju2026.Repositorio
{
    /// <summary>
    /// Guarda y verifica contraseñas sin almacenarlas nunca en texto plano.
    /// Usa PBKDF2 con SHA-256, una sal aleatoria distinta por contraseña y muchas iteraciones,
    /// lo que hace muy lento probar contraseñas una por una si alguien llegara a copiar la base.
    /// Formato guardado: PBKDF2$iteraciones$sal$hash (sal y hash en base64).
    /// </summary>
    public static class HashContrasenia
    {
        public const string Prefijo = "PBKDF2$";

        private const int Iteraciones = 210_000;
        private const int TamanioSal = 16;
        private const int TamanioHash = 32;

        // Hash de mentira, para tardar lo mismo cuando el usuario no existe
        // (así no se puede averiguar qué usuarios existen midiendo el tiempo de respuesta).
        private static readonly string HashFalso = Crear("contrasenia-falsa-para-igualar-tiempos");

        public static string Crear(string contrasenia)
        {
            var sal = RandomNumberGenerator.GetBytes(TamanioSal);
            var hash = Rfc2898DeriveBytes.Pbkdf2(contrasenia, sal, Iteraciones, HashAlgorithmName.SHA256, TamanioHash);
            return $"{Prefijo}{Iteraciones}${Convert.ToBase64String(sal)}${Convert.ToBase64String(hash)}";
        }

        public static bool Verificar(string contrasenia, string? guardado)
        {
            if (string.IsNullOrEmpty(guardado) || !guardado.StartsWith(Prefijo, StringComparison.Ordinal))
                return false;

            var partes = guardado.Substring(Prefijo.Length).Split('$');
            if (partes.Length != 3 || !int.TryParse(partes[0], out var iteraciones) || iteraciones < 1)
                return false;

            try
            {
                var sal = Convert.FromBase64String(partes[1]);
                var esperado = Convert.FromBase64String(partes[2]);
                var calculado = Rfc2898DeriveBytes.Pbkdf2(contrasenia, sal, iteraciones, HashAlgorithmName.SHA256, esperado.Length);
                return CryptographicOperations.FixedTimeEquals(calculado, esperado);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        // Siempre devuelve false, pero tarda lo mismo que verificar una contraseña real.
        public static bool VerificarSinUsuario(string contrasenia)
        {
            Verificar(contrasenia, HashFalso);
            return false;
        }
    }
}
