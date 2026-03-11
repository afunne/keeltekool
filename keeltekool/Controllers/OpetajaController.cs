using keeltekool.Data;
using keeltekool.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace keeltekool.Controllers
{
    [Authorize(Roles = "Opetaja")]
    public class OpetajaController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public OpetajaController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Opetaja/Toolaud - Õpetaja töölaud
        public async Task<IActionResult> Toolaud()
        {
            var userId = _userManager.GetUserId(User);

            var minuKoolitused = await _context.Koolitused
                .Include(k => k.Keelekursus)
                .Include(k => k.Registreerimised)
                    .ThenInclude(r => r.User)
                .Where(k => k.Opetaja.ApplicationUserId == userId)
                .OrderBy(k => k.AlgusKuupaev)
                .ToListAsync();

            var opetaja = await _context.Opetajad
                .FirstOrDefaultAsync(o => o.ApplicationUserId == userId);

            ViewBag.Opetaja = opetaja;
            return View(minuKoolitused);
        }

        // GET: Opetaja/KoolitusOspilased/5
        public async Task<IActionResult> KoolitusOpilased(int id)
        {
            var userId = _userManager.GetUserId(User);

            var koolitus = await _context.Koolitused
                .Include(k => k.Keelekursus)
                .Include(k => k.Opetaja)
                .Include(k => k.Registreerimised)
                    .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(k => k.Id == id && k.Opetaja.ApplicationUserId == userId);

            if (koolitus == null) return NotFound();

            return View(koolitus);
        }
    }
}
