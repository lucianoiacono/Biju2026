using System;
using System.Collections.Generic;
using System.Text;

namespace Biju2026.Servicios.servicioHTTP
{
    public interface IHttpServicio
    {
        Task<HttpResp<T?>> GetAsync<T>(string url);
        Task<HttpResp<TResp?>> PostAsync<T, TResp>(string url, T DTO);
        Task<HttpResp<TResp?>> PutAsync<T, TResp>(string url, T DTO);
        Task<HttpResp<TResp?>> DeleteAsync<TResp>(string url);
    }
}
