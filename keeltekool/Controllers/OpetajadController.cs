using keeltekool.Data;
using keeltekool.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace keeltekool.Controllers
{
    public class OpetajadController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OpetajadController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Opetajad - avalik nimekiri
        public async Task<IActionResult> Index()
        {
            var opetajad = await _context.Opetajad
                .Include(o => o.Koolitused)
                    .ThenInclude(k => k.Keelekursus)
                .OrderBy(o => o.Nimi)
                .ToListAsync();

            return View(opetajad);
        }
    }
}
