using System;
using System.Collections.Generic;
using System.Text;

namespace Biju2026.Servicios.servicioHTTP
{
    public class HttpResp<T>
    {
        public T? Respuesta { get; }
        public bool Error { get; }
        public HttpResponseMessage? HttpResponseMessage { get; }
        public string? MensajeError { get; }

        public HttpResp(T? respuesta, bool error, HttpResponseMessage? httpResponseMessage, string? mensajeError)
        {
            Respuesta = respuesta;
            Error = error;
            HttpResponseMessage = httpResponseMessage;
            MensajeError = mensajeError;
        }
    }
}
