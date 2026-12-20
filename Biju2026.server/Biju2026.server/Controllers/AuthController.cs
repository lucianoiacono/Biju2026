using System.Security.Claims;
using Biju2026.BD.Datos;
using Biju2026.Repositorio;
using Biju2026.Shared;
using Biju2026.Shared.DTO;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace Biju2026.server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private static readonly TimeSpan DuracionSesion = TimeSpan.FromDays(14);

        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/Auth/login
        // Limitado a pocos intentos por minuto (política "login" en Program.cs) para que nadie
        // pueda probar contraseñas sin parar.
        [HttpPost("login")]
        [AllowAnonymous]
        [EnableRateLimiting("login")]
        public async Task<ActionResult<SesionDTO>> Login([FromBody] LoginDTO dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Nombre) || string.IsNullOrEmpty(dto.Contrasenia))
                return BadRequest("Ingresá tu usuario y tu contraseña.");

            var nombre = dto.Nombre.Trim();
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Nombre == nombre);

            var correcta = usuario != null
                ? HashContrasenia.Verificar(dto.Contrasenia, usuario.Contrasenia)
                : HashContrasenia.VerificarSinUsuario(dto.Contrasenia);

            // El mismo mensaje si falla el usuario o la contraseña: no se revela cuál de los dos es.
            if (usuario == null || !correcta)
                return Unauthorized("Usuario o contraseña incorrectos.");

            var identidad = new ClaimsIdentity(
                new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                    new Claim(ClaimTypes.Name, usuario.Nombre),
                    new Claim(ClaimTypes.Role, usuario.Rol)
                },
                CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identidad),
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.Add(DuracionSesion)
                });

            return Ok(new SesionDTO { Autenticado = true, Nombre = usuario.Nombre, Rol = usuario.Rol });
        }

        // POST: api/Auth/logout
        [HttpPost("logout")]
        [AllowAnonymous]
        public async Task<ActionResult<SesionDTO>> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Ok(new SesionDTO { Autenticado = false });
        }

        // GET: api/Auth/me
        // Responde siempre 200: dice si hay una sesión abierta, sin generar errores en la consola.
        [HttpGet("me")]
        [AllowAnonymous]
        public ActionResult<SesionDTO> Me()
        {
            if (User.Identity?.IsAuthenticated == true)
                return Ok(new SesionDTO
                {
                    Autenticado = true,
                    Nombre = User.Identity.Name ?? string.Empty,
                    Rol = User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty
                });

            return Ok(new SesionDTO { Autenticado = false });
        }
    }
}
