using System;
using System.Collections.Generic;
using System.Text;
using Biju2026.BD.Datos.Entity;

namespace Biju2026.Repositorio
{
    public interface IClienteRepositorio : IRepositorio<Cliente>
    {
        // usuarioId = null devuelve todos los clientes (admin)
        Task<List<Cliente>> SelectDe(int? usuarioId);
    }
}
