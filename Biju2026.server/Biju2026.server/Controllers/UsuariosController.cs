using Biju2026.BD.Datos;
using Biju2026.BD.Datos.Entity;
using Biju2026.Repositorio;
using Biju2026.server.Seguridad;
using Biju2026.Shared;
using Biju2026.Shared.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Biju2026.server.Controllers
{
    // Solo el admin puede ver y crear usuarios
    [Authorize(Roles = Roles.Admin)]
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private const int LargoMinimoContrasenia = 8;
        private const int LargoMaximoNombre = 50;

        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<UsuarioDTO>>> Get()
        {
            var usuarios = await _context.Usuarios
                .OrderBy(u => u.Nombre)
                .Select(u => new UsuarioDTO { Id = u.Id, Nombre = u.Nombre, Rol = u.Rol })
                .ToListAsync();

            return Ok(usuarios);
        }

        [HttpPost]
        public async Task<ActionResult<UsuarioDTO>> Post([FromBody] UsuarioCrearDTO dto)
        {
            var nombre = dto?.Nombre?.Trim();

            if (string.IsNullOrWhiteSpace(nombre))
                return BadRequest("El nombre es obligatorio.");

            if (nombre.Length > LargoMaximoNombre)
                return BadRequest($"El nombre no puede tener más de {LargoMaximoNombre} caracteres.");

            if (dto!.Contrasenia == null || dto.Contrasenia.Length < LargoMinimoContrasenia)
                return BadRequest($"La contraseña debe tener al menos {LargoMinimoContrasenia} caracteres.");

            if (!Roles.EsValido(dto.Rol))
                return BadRequest("El rol no es válido.");

            if (await _context.Usuarios.AnyAsync(u => u.Nombre == nombre))
                return BadRequest("Ya existe un usuario con ese nombre.");

            var usuario = new Usuario
            {
                Nombre = nombre,
                Contrasenia = HashContrasenia.Crear(dto.Contrasenia),
                Rol = dto.Rol
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return Ok(new UsuarioDTO { Id = usuario.Id, Nombre = usuario.Nombre, Rol = usuario.Rol });
        }

        // PUT: api/Usuarios/5/contrasenia
        [HttpPut("{id:int}/contrasenia")]
        public async Task<ActionResult<UsuarioDTO>> CambiarContrasenia(int id, [FromBody] ContraseniaDTO dto)
        {
            if (dto?.Contrasenia == null || dto.Contrasenia.Length < LargoMinimoContrasenia)
                return BadRequest($"La contraseña debe tener al menos {LargoMinimoContrasenia} caracteres.");

            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);
            if (usuario == null)
                return NotFound("Usuario no encontrado.");

            usuario.Contrasenia = HashContrasenia.Crear(dto.Contrasenia);
            await _context.SaveChangesAsync();

            // Se responde con datos (no vacío) porque el cliente HTTP espera un JSON
            return Ok(new UsuarioDTO { Id = usuario.Id, Nombre = usuario.Nombre, Rol = usuario.Rol });
        }

        // DELETE: api/Usuarios/5
        // Solo se puede borrar un usuario que todavía no cargó ventas ni clientes.
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<UsuarioDTO>> Delete(int id)
        {
            if (id == User.UsuarioId())
                return BadRequest("No podés borrar tu propio usuario.");

            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);
            if (usuario == null)
                return NotFound("Usuario no encontrado.");

            var tieneDatos = await _context.Ventas.AnyAsync(v => v.UsuarioId == id)
                || await _context.Clientes.AnyAsync(c => c.UsuarioId == id);

            if (tieneDatos)
                return BadRequest("Este usuario ya tiene ventas o clientes cargados, así que no se puede borrar.");

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();

            return Ok(new UsuarioDTO { Id = usuario.Id, Nombre = usuario.Nombre, Rol = usuario.Rol });
        }
    }
}
