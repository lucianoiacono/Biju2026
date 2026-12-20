using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Biju2026.BD.Datos;
using Biju2026.BD.Datos.Entity;
using Biju2026.Repositorio;

namespace Biju2026.server.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : ControllerBase
    {
        // 1. Inyectás el repositorio de Cliente
        private readonly IClienteRepositorio _repositorio;

        public ClientesController(IClienteRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        [HttpGet]
        public async Task<ActionResult<List<Cliente>>> Get()
        {
            return await _repositorio.Select();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Cliente>> GetById(int id)
        {
            var cliente = await _repositorio.SelectById(id);
            if (cliente == null) return NotFound();

            return cliente;
        }

        [HttpPost]
        public async Task<ActionResult<Cliente>> Post(Cliente cliente)
        {
            var nuevoCliente = await _repositorio.Insert(cliente);
            return Ok(nuevoCliente);
        }
    }
    //[ApiController]
    //[Route("api/[controller]")]
    //public class ClienteController : ControllerBase
    //{
    //    private readonly AppDbContext _context;

    //    public ClienteController(AppDbContext context)
    //    {
    //        _context = context;
    //    }

    //    // GET: api/Cliente
    //    [HttpGet]
    //    public async Task<ActionResult<List<Cliente>>> Get()
    //    {
    //        return Ok(await _context.Clientes.ToListAsync());
    //    }

    //    // POST: api/Cliente 
    //    [HttpPost]
    //    public async Task<ActionResult<Cliente>> Post(Cliente cliente)
    //    {
    //        _context.Clientes.Add(cliente);
    //        await _context.SaveChangesAsync();
    //        return Ok(cliente);
    //    }
    //}
}