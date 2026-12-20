using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Biju2026.BD.Datos;
using Biju2026.BD.Datos.Entity;
using Biju2026.Repositorio;
using Biju2026.server.Seguridad;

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
            // La vendedora recibe solo sus clientes; el admin, todos
            return await _repositorio.SelectDe(User.FiltroDeUsuario());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Cliente>> GetById(int id)
        {
            var cliente = await _repositorio.SelectById(id);
            if (cliente == null || !PuedeVer(cliente)) return NotFound();

            return cliente;
        }

        [HttpPost]
        public async Task<ActionResult<Cliente>> Post(Cliente cliente)
        {
            var usuarioId = User.UsuarioId();
            if (usuarioId == null)
                return Unauthorized();

            // El cliente queda a nombre de quien lo carga, sin importar lo que mande el navegador
            cliente.Id = 0;
            cliente.UsuarioId = usuarioId;

            var nuevoCliente = await _repositorio.Insert(cliente);
            return Ok(nuevoCliente);
        }

        private bool PuedeVer(Cliente cliente)
        {
            return User.EsAdmin() || cliente.UsuarioId == User.UsuarioId();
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