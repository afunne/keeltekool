using keeltekool.Data;
using keeltekool.Models;
using keeltekool.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace keeltekool.Controllers
{
    public class KoolitusedController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public KoolitusedController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Koolitused - avalik nimekiri
        public async Task<IActionResult> Index()
        {
            var koolitused = await _context.Koolitused
                .Include(k => k.Keelekursus)
                .Include(k => k.Opetaja)
                .Include(k => k.Registreerimised)
                .OrderBy(k => k.AlgusKuupaev)
                .ToListAsync();

            string? userId = _userManager.GetUserId(User);

            var viewModelid = koolitused.Select(k => new KoolitusViewModel
            {
                Koolitus = k,
                OsalejaidArv = k.Registreerimised.Count(r => r.Staatus != RegistreerimiseStaatus.Tyhistatud),
                GruppTais = k.Registreerimised.Count(r => r.Staatus != RegistreerimiseStaatus.Tyhistatud) >= k.MaxOsalejaid,
                OnRegistreeritud = userId != null && k.Registreerimised.Any(r => r.ApplicationUserId == userId && r.Staatus != RegistreerimiseStaatus.Tyhistatud)
            }).ToList();

            return View(viewModelid);
        }

        // GET: Koolitused/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var koolitus = await _context.Koolitused
                .Include(k => k.Keelekursus)
                .Include(k => k.Opetaja)
                .Include(k => k.Registreerimised)
                .FirstOrDefaultAsync(k => k.Id == id);

            if (koolitus == null) return NotFound();

            string? userId = _userManager.GetUserId(User);
            var vm = new KoolitusViewModel
            {
                Koolitus = koolitus,
                OsalejaidArv = koolitus.Registreerimised.Count(r => r.Staatus != RegistreerimiseStaatus.Tyhistatud),
                GruppTais = koolitus.Registreerimised.Count(r => r.Staatus != RegistreerimiseStaatus.Tyhistatud) >= koolitus.MaxOsalejaid,
                OnRegistreeritud = userId != null && koolitus.Registreerimised.Any(r => r.ApplicationUserId == userId && r.Staatus != RegistreerimiseStaatus.Tyhistatud)
            };

            return View(vm);
        }

        // POST: Registreeru koolitusele
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Opilane")]
        public async Task<IActionResult> Registreeru(int koolitusId)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return Unauthorized();

            var koolitus = await _context.Koolitused
                .Include(k => k.Registreerimised)
                .FirstOrDefaultAsync(k => k.Id == koolitusId);

            if (koolitus == null) return NotFound();

            // Kontroll: topelt registreerimine
            bool onJuba = koolitus.Registreerimised.Any(r => r.ApplicationUserId == userId && r.Staatus != RegistreerimiseStaatus.Tyhistatud);
            if (onJuba)
            {
                TempData["Viga"] = "Oled juba sellele koolitusele registreeritud.";
                return RedirectToAction(nameof(Index));
            }

            // Kontroll: grupp täis
            int osalejaid = koolitus.Registreerimised.Count(r => r.Staatus != RegistreerimiseStaatus.Tyhistatud);
            if (osalejaid >= koolitus.MaxOsalejaid)
            {
                TempData["Viga"] = "Kahjuks on grupp täis.";
                return RedirectToAction(nameof(Index));
            }

            var reg = new Registreerimine
            {
                KoolitusId = koolitusId,
                ApplicationUserId = userId,
                Staatus = RegistreerimiseStaatus.Ootel,
                RegistreerimiseKuupaev = DateTime.Now
            };

            _context.Registreerimised.Add(reg);
            await _context.SaveChangesAsync();

            TempData["Teade"] = "Registreerimine edukalt esitatud! Direktor kinnitab sinu koha.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Tühista registreerimine
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Opilane")]
        public async Task<IActionResult> Tyhistа(int registreerimineId)
        {
            var userId = _userManager.GetUserId(User);
            var reg = await _context.Registreerimised.FindAsync(registreerimineId);

            if (reg == null || reg.ApplicationUserId != userId) return NotFound();

            reg.Staatus = RegistreerimiseStaatus.Tyhistatud;
            await _context.SaveChangesAsync();

            TempData["Teade"] = "Registreerimine tühistatud.";
            return RedirectToAction("MinuKoolitused", "Opilane");
        }
    }
}
