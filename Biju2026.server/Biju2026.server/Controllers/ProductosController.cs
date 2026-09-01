using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Biju2026.BD.Datos;
using Biju2026.BD.Datos.Entity;

namespace Biju2026.server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Productos
        [HttpGet]
        public async Task<ActionResult<List<Producto>>> Get()
        {
            return Ok(await _context.Productos.ToListAsync());
        }
        // PUT: api/Productos/5 
        [HttpPut("{id:int}")]
        public async Task<ActionResult> Put(int id, Producto producto)
        {
            if (id != producto.Id)
            {
                return BadRequest("El ID de la URL no coincide con el del producto.");
            }

            var existe = await _context.Productos.AnyAsync(p => p.Id == id);
            if (!existe)
            {
                return NotFound($"No existe el producto con ID {id}.");
            }

            _context.Update(producto);
            await _context.SaveChangesAsync();
            return Ok();
        }

        // DELETE: api/Productos/5 
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null)
            {
                return NotFound($"No se encontró el producto con ID {id}.");
            }

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();
            return Ok();
        }

        // GET: api/Productos/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Producto>> GetById(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) return NotFound("Producto no encontrado.");
            return Ok(producto);
        }

        // POST: api/Productos 
        [HttpPost]
        public async Task<ActionResult<Producto>> Post(Producto producto)
        {
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = producto.Id }, producto);
        }
    }
}