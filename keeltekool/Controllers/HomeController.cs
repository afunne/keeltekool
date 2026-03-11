using System.Diagnostics;
using keeltekool.Data;
using keeltekool.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace keeltekool.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var koolitused = await _context.Koolitused
                .Include(k => k.Keelekursus)
                .Include(k => k.Opetaja)
                .Include(k => k.Registreerimised)
                .OrderBy(k => k.AlgusKuupaev)
                .Take(4)
                .ToListAsync();
            return View(koolitused);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
