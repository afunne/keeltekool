using keeltekool.Data;
using keeltekool.Models;
using keeltekool.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace keeltekool.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IWebHostEnvironment env)
        {
            _context = context;
            _userManager = userManager;
            _env = env;
        }

        // ========== TÖÖLAUD ==========
        public async Task<IActionResult> Index()
        {
            ViewBag.OpetajaidArv = await _context.Opetajad.CountAsync();
            ViewBag.KoolitusedArv = await _context.Koolitused.CountAsync();
            ViewBag.KeelekursusedArv = await _context.Keelekursused.CountAsync();
            ViewBag.RegistreerimisedArv = await _context.Registreerimised.CountAsync(r => r.Staatus == RegistreerimiseStaatus.Ootel);
            return View();
        }

        // ========== KEELEKURSUSED ==========
        public async Task<IActionResult> Keelekursused()
        {
            var kursused = await _context.Keelekursused.Include(k => k.Koolitused).OrderBy(k => k.Keel).ThenBy(k => k.Tase).ToListAsync();
            return View(kursused);
        }

        [HttpGet]
        public IActionResult LisaKursus()
        {
            return View(new Keelekursus());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LisaKursus(Keelekursus kursus)
        {
            if (!ModelState.IsValid) return View(kursus);
            _context.Keelekursused.Add(kursus);
            await _context.SaveChangesAsync();
            TempData["Teade"] = $"Kursus '{kursus.Nimetus}' lisatud.";
            return RedirectToAction(nameof(Keelekursused));
        }

        [HttpGet]
        public async Task<IActionResult> MuutaKursus(int id)
        {
            var kursus = await _context.Keelekursused.FindAsync(id);
            if (kursus == null) return NotFound();
            return View(kursus);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MuutaKursus(Keelekursus kursus)
        {
            if (!ModelState.IsValid) return View(kursus);
            _context.Keelekursused.Update(kursus);
            await _context.SaveChangesAsync();
            TempData["Teade"] = "Kursus uuendatud.";
            return RedirectToAction(nameof(Keelekursused));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KustutaKursus(int id)
        {
            var kursus = await _context.Keelekursused.FindAsync(id);
            if (kursus != null)
            {
                _context.Keelekursused.Remove(kursus);
                await _context.SaveChangesAsync();
                TempData["Teade"] = "Kursus kustutatud.";
            }
            return RedirectToAction(nameof(Keelekursused));
        }

        // ========== ÕPETAJAD ==========
        public async Task<IActionResult> Opetajad()
        {
            var opetajad = await _context.Opetajad.Include(o => o.User).OrderBy(o => o.Nimi).ToListAsync();
            return View(opetajad);
        }

        [HttpGet]
        public IActionResult LisaOpetaja()
        {
            return View(new LisaOpetajaViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LisaOpetaja(LisaOpetajaViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            // Kontrolli kas e-post on juba kasutusel
            if (await _userManager.FindByEmailAsync(vm.Email) != null)
            {
                ModelState.AddModelError("Email", "See e-postiaadress on juba kasutusel.");
                return View(vm);
            }

            // Loo kasutajakonto
            var user = new ApplicationUser
            {
                UserName = vm.Email,
                Email = vm.Email,
                Nimi = vm.Nimi,
                EmailConfirmed = true
            };
            var result = await _userManager.CreateAsync(user, vm.Password);
            if (!result.Succeeded)
            {
                foreach (var e in result.Errors) ModelState.AddModelError(string.Empty, e.Description);
                return View(vm);
            }
            await _userManager.AddToRoleAsync(user, "Opetaja");

            // Lae foto üles
            string? fotoPath = null;
            if (vm.Foto != null && vm.Foto.Length > 0)
            {
                var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", "opetajad");
                Directory.CreateDirectory(uploadsDir);
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(vm.Foto.FileName)}";
                var filePath = Path.Combine(uploadsDir, fileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await vm.Foto.CopyToAsync(stream);
                fotoPath = $"/uploads/opetajad/{fileName}";
            }

            // Loo õpetaja profiil
            var opetaja = new Opetaja
            {
                Nimi = vm.Nimi,
                Kvalifikatsioon = vm.Kvalifikatsioon,
                FotoPath = fotoPath,
                ApplicationUserId = user.Id
            };
            _context.Opetajad.Add(opetaja);
            await _context.SaveChangesAsync();

            TempData["Teade"] = $"Õpetaja {vm.Nimi} lisatud edukalt.";
            return RedirectToAction(nameof(Opetajad));
        }

        [HttpGet]
        public async Task<IActionResult> MuutaOpetaja(int id)
        {
            var opetaja = await _context.Opetajad.FindAsync(id);
            if (opetaja == null) return NotFound();

            return View(new MuutaOpetajaViewModel
            {
                Id = opetaja.Id,
                Nimi = opetaja.Nimi,
                Kvalifikatsioon = opetaja.Kvalifikatsioon,
                OlemasolevFotoPath = opetaja.FotoPath
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MuutaOpetaja(MuutaOpetajaViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var opetaja = await _context.Opetajad.Include(o => o.User).FirstOrDefaultAsync(o => o.Id == vm.Id);
            if (opetaja == null) return NotFound();

            opetaja.Nimi = vm.Nimi;
            opetaja.Kvalifikatsioon = vm.Kvalifikatsioon;

            // Uuenda nimi ka kasutajakontol
            if (opetaja.User != null)
            {
                opetaja.User.Nimi = vm.Nimi;
                await _userManager.UpdateAsync(opetaja.User);
            }

            // Lae uus foto üles kui lisati
            if (vm.Foto != null && vm.Foto.Length > 0)
            {
                var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", "opetajad");
                Directory.CreateDirectory(uploadsDir);
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(vm.Foto.FileName)}";
                var filePath = Path.Combine(uploadsDir, fileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await vm.Foto.CopyToAsync(stream);
                opetaja.FotoPath = $"/uploads/opetajad/{fileName}";
            }

            await _context.SaveChangesAsync();
            TempData["Teade"] = $"Õpetaja {opetaja.Nimi} andmed uuendatud.";
            return RedirectToAction(nameof(Opetajad));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KustutaOpetaja(int id)
        {
            var opetaja = await _context.Opetajad.Include(o => o.User).FirstOrDefaultAsync(o => o.Id == id);
            if (opetaja == null) return NotFound();

            var nimi = opetaja.Nimi;
            _context.Opetajad.Remove(opetaja);
            await _context.SaveChangesAsync();

            // Kustuta ka kasutajakonto
            if (opetaja.User != null)
                await _userManager.DeleteAsync(opetaja.User);

            TempData["Teade"] = $"Õpetaja {nimi} kustutatud.";
            return RedirectToAction(nameof(Opetajad));
        }

        // ========== KOOLITUSED ==========
        public async Task<IActionResult> Koolitused()
        {
            var koolitused = await _context.Koolitused
                .Include(k => k.Keelekursus)
                .Include(k => k.Opetaja)
                .Include(k => k.Registreerimised)
                .OrderBy(k => k.AlgusKuupaev)
                .ToListAsync();
            return View(koolitused);
        }

        [HttpGet]
        public async Task<IActionResult> LisaKoolitus()
        {
            await LaadiDropdownid();
            return View(new Koolitus { AlgusKuupaev = DateTime.Today, LoppKuupaev = DateTime.Today.AddMonths(3) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LisaKoolitus(Koolitus koolitus)
        {
            if (!ModelState.IsValid)
            {
                await LaadiDropdownid();
                return View(koolitus);
            }
            _context.Koolitused.Add(koolitus);
            await _context.SaveChangesAsync();
            TempData["Teade"] = "Koolitus lisatud.";
            return RedirectToAction(nameof(Koolitused));
        }

        [HttpGet]
        public async Task<IActionResult> MuutaKoolitus(int id)
        {
            var koolitus = await _context.Koolitused.FindAsync(id);
            if (koolitus == null) return NotFound();
            await LaadiDropdownid(koolitus.KeelekursusId, koolitus.OpetajaId);
            return View(koolitus);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MuutaKoolitus(Koolitus koolitus)
        {
            if (!ModelState.IsValid)
            {
                await LaadiDropdownid(koolitus.KeelekursusId, koolitus.OpetajaId);
                return View(koolitus);
            }
            _context.Koolitused.Update(koolitus);
            await _context.SaveChangesAsync();
            TempData["Teade"] = "Koolitus uuendatud.";
            return RedirectToAction(nameof(Koolitused));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KustutaKoolitus(int id)
        {
            var koolitus = await _context.Koolitused.FindAsync(id);
            if (koolitus != null)
            {
                _context.Koolitused.Remove(koolitus);
                await _context.SaveChangesAsync();
                TempData["Teade"] = "Koolitus kustutatud.";
            }
            return RedirectToAction(nameof(Koolitused));
        }

        // ========== REGISTREERIMISED ==========
        public async Task<IActionResult> Registreerimised()
        {
            var registreerimised = await _context.Registreerimised
                .Include(r => r.User)
                .Include(r => r.Koolitus)
                    .ThenInclude(k => k.Keelekursus)
                .Include(r => r.Koolitus)
                    .ThenInclude(k => k.Opetaja)
                .OrderByDescending(r => r.RegistreerimiseKuupaev)
                .ToListAsync();
            return View(registreerimised);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KinnitaRegistreerimine(int id)
        {
            var reg = await _context.Registreerimised.FindAsync(id);
            if (reg != null)
            {
                reg.Staatus = RegistreerimiseStaatus.Kinnitatud;
                await _context.SaveChangesAsync();
                TempData["Teade"] = "Registreerimine kinnitatud.";
            }
            return RedirectToAction(nameof(Registreerimised));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TyhistaRegistreerimine(int id)
        {
            var reg = await _context.Registreerimised.FindAsync(id);
            if (reg != null)
            {
                reg.Staatus = RegistreerimiseStaatus.Tyhistatud;
                await _context.SaveChangesAsync();
                TempData["Teade"] = "Registreerimine tühistatud.";
            }
            return RedirectToAction(nameof(Registreerimised));
        }

        // ========== E-KIRJA SAATMINE ==========
        [HttpGet]
        public async Task<IActionResult> SaadaEmail(int koolitusId)
        {
            var koolitus = await _context.Koolitused
                .Include(k => k.Keelekursus)
                .FirstOrDefaultAsync(k => k.Id == koolitusId);
            if (koolitus == null) return NotFound();

            ViewBag.KoolitusNimi = koolitus.Keelekursus.Nimetus;
            return View(new SendEmailViewModel { KoolitusId = koolitusId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaadaEmail(SendEmailViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var registreerimised = await _context.Registreerimised
                .Include(r => r.User)
                .Where(r => r.KoolitusId == vm.KoolitusId && r.Staatus == RegistreerimiseStaatus.Kinnitatud)
                .ToListAsync();

            // NB! Päris rakenduses kasutaks IEmailSender teenust
            // Siinkohal kuvame teate kui palju e-kirju oleks saadetud
            var emailid = registreerimised.Select(r => r.User.Email).Where(e => e != null).ToList();
            TempData["Teade"] = $"E-kiri saadetud {emailid.Count} õpilasele: {string.Join(", ", emailid)}";

            return RedirectToAction(nameof(Koolitused));
        }

        // ========== ABIMEETODID ==========
        private async Task LaadiDropdownid(int? valitudKursusId = null, int? valitudOpetajaId = null)
        {
            ViewBag.Keelekursused = new SelectList(await _context.Keelekursused.OrderBy(k => k.Nimetus).ToListAsync(), "Id", "Nimetus", valitudKursusId);
            ViewBag.Opetajad = new SelectList(await _context.Opetajad.OrderBy(o => o.Nimi).ToListAsync(), "Id", "Nimi", valitudOpetajaId);
        }
    }
}
