using System.Net;
using Biju2026.Servicios.servicioHTTP;
using Biju2026.Shared.DTO;

namespace Biju2026WA.Cliente
{
    /// <summary>
    /// Sabe si hay una sesión iniciada. La seguridad real está en el servidor (cada pedido a la API
    /// exige la cookie de sesión); esto solo decide qué se muestra: el login o el sistema.
    /// </summary>
    public class SesionServicio
    {
        private readonly IHttpServicio http;

        public SesionServicio(IHttpServicio http)
        {
            this.http = http;
        }

        public SesionDTO Actual { get; private set; } = new SesionDTO();

        // false hasta que se consulta al servidor por primera vez
        public bool Cargada { get; private set; }

        public bool Autenticado => Actual.Autenticado;

        public string Nombre => Actual.Nombre;

        public bool EsAdmin => Actual.EsAdmin;

        public event Action? Cambio;

        // Pregunta al servidor si la sesión sigue abierta
        public async Task Verificar()
        {
            var respuesta = await http.GetAsync<SesionDTO>("api/Auth/me");

            Actual = respuesta.Error
                ? new SesionDTO()
                : respuesta.Respuesta ?? new SesionDTO();
            Cargada = true;
            Cambio?.Invoke();
        }

        // Devuelve null si el ingreso salió bien, o el mensaje de error para mostrar
        public async Task<string?> Ingresar(string nombre, string contrasenia)
        {
            var respuesta = await http.PostAsync<LoginDTO, SesionDTO>(
                "api/Auth/login",
                new LoginDTO { Nombre = nombre, Contrasenia = contrasenia });

            if (respuesta.Error)
            {
                if (respuesta.HttpResponseMessage == null)
                    return "No se pudo conectar con el servidor.";

                if (respuesta.HttpResponseMessage.StatusCode == HttpStatusCode.TooManyRequests)
                    return "Demasiados intentos. Esperá un minuto y probá de nuevo.";

                return string.IsNullOrWhiteSpace(respuesta.MensajeError)
                    ? "No se pudo iniciar sesión."
                    : respuesta.MensajeError;
            }

            Actual = respuesta.Respuesta ?? new SesionDTO();
            Cargada = true;
            Cambio?.Invoke();
            return null;
        }

        public async Task Salir()
        {
            await http.PostAsync<object, SesionDTO>("api/Auth/logout", new object());

            Actual = new SesionDTO();
            Cambio?.Invoke();
        }
    }
}
