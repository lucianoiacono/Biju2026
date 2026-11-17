using System;
using System.Collections.Generic;
using System.Text;
using Biju2026.BD.Datos;
using Biju2026.BD.Datos.Entity;

namespace Biju2026.Repositorio
{
    public class ClienteRepositorio : Repositorio<Cliente>, IClienteRepositorio
    {
        public ClienteRepositorio(AppDbContext context) : base(context)
        {
        }
    }
}
