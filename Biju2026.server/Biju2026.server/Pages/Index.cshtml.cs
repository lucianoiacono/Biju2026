using Biju2026.BD.Datos;
using Biju2026.BD.Datos.Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Biju2026.server.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public string? Q { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Categoria { get; set; }

        public List<Producto> Productos { get; set; } = new List<Producto>();

        public List<string> Categorias { get; set; } = new List<string>();

        public async Task OnGetAsync()
        {
            var activos = _context.Productos.AsNoTracking().Where(p => p.Activo);

            Categorias = await activos
                .Where(p => p.Categoria != "")
                .Select(p => p.Categoria)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            var consulta = activos;

            var texto = (Q ?? string.Empty).Trim();
            if (texto.Length > 0)
                consulta = consulta.Where(p => p.Nombre.Contains(texto) || p.Categoria.Contains(texto));

            if (!string.IsNullOrWhiteSpace(Categoria))
                consulta = consulta.Where(p => p.Categoria == Categoria);

            // Primero los que tienen stock
            Productos = await consulta
                .OrderByDescending(p => p.Stock > 0)
                .ThenBy(p => p.Nombre)
                .ToListAsync();
        }
    }
}
