using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WatchStore.Models;

namespace WatchStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly WatchDbContext _context;

        public HomeController(WatchDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var latest = await _context.Watches
                .OrderByDescending(w => w.WatchID)
                .Take(4)
                .ToListAsync();
            return View(latest);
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