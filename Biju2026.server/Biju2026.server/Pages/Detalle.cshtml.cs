using Biju2026.BD.Datos;
using Biju2026.BD.Datos.Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Biju2026.server.Pages
{
    public class DetalleModel : PageModel
    {
        private readonly AppDbContext _context;

        public DetalleModel(AppDbContext context)
        {
            _context = context;
        }

        public Producto? Producto { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Producto = await _context.Productos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id && p.Activo);

            if (Producto == null)
                return NotFound();

            return Page();
        }
    }
}
