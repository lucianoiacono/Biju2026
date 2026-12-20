using System;
using System.Collections.Generic;
using System.Text;
using Biju2026.BD.Datos;
using Biju2026.BD.Datos.Entity;
using Microsoft.EntityFrameworkCore;

namespace Biju2026.Repositorio
{
    public class ClienteRepositorio : Repositorio<Cliente>, IClienteRepositorio
    {
        private readonly AppDbContext _context;

        public ClienteRepositorio(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Cliente>> SelectDe(int? usuarioId)
        {
            var consulta = _context.Clientes.AsQueryable();

            if (usuarioId != null)
                consulta = consulta.Where(c => c.UsuarioId == usuarioId);

            return await consulta.ToListAsync();
        }
    }
}
