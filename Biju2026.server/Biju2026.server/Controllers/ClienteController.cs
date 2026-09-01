using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Biju2026.BD.Datos;
using Biju2026.BD.Datos.Entity;

namespace Biju2026.server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ClienteController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Cliente
        [HttpGet]
        public async Task<ActionResult<List<Cliente>>> Get()
        {
            return Ok(await _context.Clientes.ToListAsync());
        }

        // POST: api/Cliente 
        [HttpPost]
        public async Task<ActionResult<Cliente>> Post(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
            return Ok(cliente);
        }
    }
}