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

        #region foto
        private const long LimiteFotoBytes = 5 * 1024 * 1024;
        private const string CarpetaFotos = "img/productos";

        // Recibe la foto de un producto, la guarda dentro del sitio y la deja asociada al producto.
        [HttpPost("{id:int}/foto")]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<ActionResult> SubirFoto(
            int id,
            IFormFile? foto,
            [FromServices] AppDbContext db,
            [FromServices] IWebHostEnvironment entorno)
        {
            if (foto == null || foto.Length == 0)
                return BadRequest("No llegó ninguna foto.");

            if (foto.Length > LimiteFotoBytes)
                return BadRequest("La foto pesa demasiado (máximo 5 MB).");

            var producto = await db.Productos.FirstOrDefaultAsync(p => p.Id == id);
            if (producto == null)
                return NotFound("No se encontró el producto.");

            // No se confía en el nombre ni en el tipo que dice el navegador: se mira el contenido
            var cabecera = new byte[12];
            int leidos;
            await using (var lectura = foto.OpenReadStream())
            {
                leidos = await lectura.ReadAsync(cabecera.AsMemory(0, cabecera.Length));
            }

            var extension = ExtensionSegunContenido(cabecera, leidos);
            if (extension == null)
                return BadRequest("El archivo no es una foto válida. Usá JPG, PNG o WEBP.");

            var raiz = entorno.WebRootPath ?? Path.Combine(entorno.ContentRootPath, "wwwroot");
            var carpeta = Path.Combine(raiz, "img", "productos");
            Directory.CreateDirectory(carpeta);

            var nombreArchivo = $"p{id}-{Guid.NewGuid():N}{extension}";
            await using (var destino = System.IO.File.Create(Path.Combine(carpeta, nombreArchivo)))
            {
                await foto.CopyToAsync(destino);
            }

            // Si el producto ya tenía una foto subida desde el panel, se borra la anterior.
            // Las fotos que vinieron con el sitio (anillo.jpg, etc.) no se tocan.
            BorrarFotoSubida(producto.ImagenUrl, id, carpeta);

            producto.ImagenUrl = $"{CarpetaFotos}/{nombreArchivo}";
            await db.SaveChangesAsync();

            return Ok(new { imagenUrl = producto.ImagenUrl });
        }

        private static string? ExtensionSegunContenido(byte[] b, int largo)
        {
            if (largo >= 3 && b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF)
                return ".jpg";

            if (largo >= 4 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47)
                return ".png";

            // WEBP: "RIFF" + 4 bytes de tamaño + "WEBP"
            if (largo >= 12 && b[0] == 'R' && b[1] == 'I' && b[2] == 'F' && b[3] == 'F'
                && b[8] == 'W' && b[9] == 'E' && b[10] == 'B' && b[11] == 'P')
                return ".webp";

            return null;
        }

        private static void BorrarFotoSubida(string? imagenUrl, int id, string carpeta)
        {
            if (string.IsNullOrWhiteSpace(imagenUrl) || !imagenUrl.StartsWith(CarpetaFotos + "/"))
                return;

            var nombre = Path.GetFileName(imagenUrl);
            if (!nombre.StartsWith($"p{id}-"))
                return;

            try
            {
                var ruta = Path.Combine(carpeta, nombre);
                if (System.IO.File.Exists(ruta))
                    System.IO.File.Delete(ruta);
            }
            catch (IOException)
            {
                // Si no se puede borrar la foto vieja, no pasa nada: la nueva ya quedó guardada.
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



