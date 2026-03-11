using keeltekool.Data;
using keeltekool.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace keeltekool.Controllers
{
    [Authorize(Roles = "Opilane")]
    public class OpilaneController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public OpilaneController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Opilane/MinuKoolitused
        public async Task<IActionResult> MinuKoolitused()
        {
            var userId = _userManager.GetUserId(User);

            var registreerimised = await _context.Registreerimised
                .Include(r => r.Koolitus)
                    .ThenInclude(k => k.Keelekursus)
                .Include(r => r.Koolitus)
                    .ThenInclude(k => k.Opetaja)
                .Where(r => r.ApplicationUserId == userId)
                .OrderByDescending(r => r.RegistreerimiseKuupaev)
                .ToListAsync();

            return View(registreerimised);
        }
    }
}
