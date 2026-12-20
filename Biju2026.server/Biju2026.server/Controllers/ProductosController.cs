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
    public class ProductosController : ControllerBase
    {
        // 1. Ahora llamamos a la interfaz del repositorio, NO al DbContext
        private readonly IProductoRepositorio _repositorio;

        public ProductosController(IProductoRepositorio repositorio)
        {
            _repositorio = repositorio;
        }
        #region get
        [HttpGet]
        public async Task<ActionResult<List<Producto>>> Get()
        {
            // 2. Usamos el método Select() que viene gratis del Repositorio Genérico
            return await _repositorio.Select();
        }
        #endregion
        #region get id
        [HttpGet("{id}")]
        public async Task<ActionResult<Producto>> GetById(int id)
        {
            var producto = await _repositorio.SelectById(id);
            if (producto == null)
            {
                return NotFound($"No se encontró el producto con ID {id}");
            }
            return producto;
        }
        #endregion
        #region post
        [HttpPost]
        public async Task<ActionResult<Producto>> Post(Producto producto)
        {
            if (producto.Id != 0)
                return BadRequest("Para crear un producto el Id debe ser 0. Para modificar uno existente usá PUT.");

            try
            {
                var nuevo = await _repositorio.Insert(producto);
                return Ok(nuevo);
            }
            catch (Exception)
            {
                return BadRequest("No se pudo guardar el producto. Revisá los datos.");
            }
        }
        #endregion
        #region put
        [HttpPut("{id}")]
        public async Task<ActionResult<Producto>> Put(int id, Producto producto)
        {
            if (id != producto.Id)
            {
                return BadRequest("El ID de la URL no coincide con el ID del producto.");
            }

            try
            {
                var actualizado = await _repositorio.Update(id, producto);
                if (!actualizado)
                {
                    return NotFound($"No se encontró el producto con ID {id} para actualizar.");
                }
                return Ok(producto);
            }
            catch (Exception)
            {
                return BadRequest("No se pudo actualizar el producto. Revisá los datos.");
            }
        }
        #endregion

        #region delete
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var eliminado = await _repositorio.Delete(id);
                if (!eliminado)
                {
                    return NotFound($"No se encontró el producto con ID {id} para eliminar.");
                }
                return Ok("Producto eliminado correctamente.");
            }
            catch (Exception)
            {
                // Puede fallar si el producto ya está asociado a una venta (Foreign Key)
                return BadRequest("No se pudo eliminar el producto. Verificá que no esté incluido en ninguna venta registrada.");
            }
        }
        #endregion

    }
    //[ApiController]
    //[Route("api/[controller]")]
    //public class ProductosController : ControllerBase
    //{
    //    private readonly AppDbContext _context;

    //    public ProductosController(AppDbContext context)
    //    {
    //        _context = context;
    //    }

    //    // GET: api/Productos
    //    [HttpGet]
    //    public async Task<ActionResult<List<Producto>>> Get()
    //    {
    //        return Ok(await _context.Productos.ToListAsync());
    //    }
    //    // PUT: api/Productos/5 
    //    [HttpPut("{id:int}")]
    //    public async Task<ActionResult> Put(int id, Producto producto)
    //    {
    //        if (id != producto.Id)
    //        {
    //            return BadRequest("El ID de la URL no coincide con el del producto.");
    //        }

    //        var existe = await _context.Productos.AnyAsync(p => p.Id == id);
    //        if (!existe)
    //        {
    //            return NotFound($"No existe el producto con ID {id}.");
    //        }

    //        _context.Update(producto);
    //        await _context.SaveChangesAsync();
    //        return Ok();
    //    }


    //    // GET: api/Productos/5
    //    [HttpGet("{id:int}")]
    //    public async Task<ActionResult<Producto>> GetById(int id)
    //    {
    //        var producto = await _context.Productos.FindAsync(id);
    //        if (producto == null) return NotFound("Producto no encontrado.");
    //        return Ok(producto);
    //    }

    //    // POST: api/Productos 
    //    [HttpPost]
    //    public async Task<ActionResult<Producto>> Post(Producto producto)
    //    {
    //        _context.Productos.Add(producto);
    //        await _context.SaveChangesAsync();
    //        return CreatedAtAction(nameof(GetById), new { id = producto.Id }, producto);
    //    }
    //}
}



