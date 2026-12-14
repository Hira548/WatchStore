using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WatchStore.Models;

namespace WatchStore.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly WatchDbContext _context;

        public AdminController(WatchDbContext context)
        {
            _context = context;
        }

        // Dashboard
        public async Task<IActionResult> Index()
        {
            ViewData["WatchCount"] = await _context.Watches.CountAsync();
            ViewData["UserCount"] = await _context.Users.CountAsync();
            ViewData["AdminCount"] = await _context.Users.CountAsync(u => u.Role == "Admin");
            ViewData["TotalValue"] = await _context.Watches.SumAsync(w => (decimal?)w.Price) ?? 0m;

            var latest = await _context.Watches
                .OrderByDescending(w => w.WatchID)
                .Take(5)
                .ToListAsync();
            return View(latest);
        }

        // Manage watches
        public async Task<IActionResult> ManageWatches()
        {
            return View(await _context.Watches.OrderBy(w => w.Brand).ToListAsync());
        }

        // Manage users
        public async Task<IActionResult> ManageUsers()
        {
            return View(await _context.Users.OrderBy(u => u.FullName).ToListAsync());
        }

        // Switch a user between User and Admin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleRole(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            if (user.UserID.ToString() == User.FindFirstValue(ClaimTypes.NameIdentifier))
            {
                TempData["Error"] = "You cannot change your own role.";
                return RedirectToAction(nameof(ManageUsers));
            }

            user.Role = user.Role == "Admin" ? "User" : "Admin";
            await _context.SaveChangesAsync();

            TempData["Message"] = $"{user.FullName} is now {user.Role}.";
            return RedirectToAction(nameof(ManageUsers));
        }

        // Delete a user
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            if (user.UserID.ToString() == User.FindFirstValue(ClaimTypes.NameIdentifier))
            {
                TempData["Error"] = "You cannot delete your own account.";
                return RedirectToAction(nameof(ManageUsers));
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            TempData["Message"] = $"{user.FullName} was deleted.";
            return RedirectToAction(nameof(ManageUsers));
        }
    }
}