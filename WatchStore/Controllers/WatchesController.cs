using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WatchStore.Models;

namespace WatchStore.Controllers
{
    public class WatchesController : Controller
    {
        private readonly WatchDbContext _context;
        private readonly IWebHostEnvironment _env;

        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxImageSize = 2 * 1024 * 1024; // 2 MB

        public WatchesController(WatchDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Watches (everyone can view, with search)
        public async Task<IActionResult> Index(string? search)
        {
            var watches = _context.Watches.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                watches = watches.Where(w => w.Brand.Contains(search) || w.ModelName.Contains(search));
            }

            ViewData["Search"] = search;
            return View(await watches.OrderBy(w => w.Brand).ToListAsync());
        }

        // GET: Watches/Details/5 (everyone can view)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var watch = await _context.Watches.FirstOrDefaultAsync(m => m.WatchID == id);
            if (watch == null) return NotFound();

            return View(watch);
        }

        // GET: Watches/Create (admin only)
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Watches/Create (admin only)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Brand,ModelName,Color,Price,ReleaseDate")] Watch watch, IFormFile? imageFile)
        {
            ValidateImage(imageFile);

            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    watch.ImagePath = await SaveImageAsync(imageFile);
                }

                _context.Add(watch);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(watch);
        }

        // GET: Watches/Edit/5 (admin only)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var watch = await _context.Watches.FindAsync(id);
            if (watch == null) return NotFound();

            return View(watch);
        }

        // POST: Watches/Edit/5 (admin only)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("WatchID,Brand,ModelName,Color,Price,ReleaseDate")] Watch watch, IFormFile? imageFile)
        {
            if (id != watch.WatchID) return NotFound();

            var existing = await _context.Watches.FindAsync(id);
            if (existing == null) return NotFound();

            ValidateImage(imageFile);

            if (ModelState.IsValid)
            {
                existing.Brand = watch.Brand;
                existing.ModelName = watch.ModelName;
                existing.Color = watch.Color;
                existing.Price = watch.Price;
                existing.ReleaseDate = watch.ReleaseDate;

                if (imageFile != null && imageFile.Length > 0)
                {
                    DeleteImageFile(existing.ImagePath);
                    existing.ImagePath = await SaveImageAsync(imageFile);
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            watch.ImagePath = existing.ImagePath;
            return View(watch);
        }

        // GET: Watches/Delete/5 (admin only)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var watch = await _context.Watches.FirstOrDefaultAsync(m => m.WatchID == id);
            if (watch == null) return NotFound();

            return View(watch);
        }

        // POST: Watches/Delete (admin only)
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int WatchID)
        {
            var watch = await _context.Watches.FindAsync(WatchID);
            if (watch != null)
            {
                DeleteImageFile(watch.ImagePath);
                _context.Watches.Remove(watch);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // ---------- Image helpers ----------

        private void ValidateImage(IFormFile? file)
        {
            if (file == null || file.Length == 0) return;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
            {
                ModelState.AddModelError("imageFile", "Only JPG, PNG or WEBP images are allowed.");
            }
            else if (file.Length > MaxImageSize)
            {
                ModelState.AddModelError("imageFile", "Image must be smaller than 2 MB.");
            }
        }

        private async Task<string> SaveImageAsync(IFormFile file)
        {
            var folder = Path.Combine(_env.WebRootPath, "images", "watches");
            Directory.CreateDirectory(folder);

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            var fileName = Guid.NewGuid().ToString("N") + ext;
            var fullPath = Path.Combine(folder, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return "/images/watches/" + fileName;
        }

        private void DeleteImageFile(string? imagePath)
        {
            if (string.IsNullOrEmpty(imagePath)) return;

            var relative = imagePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.Combine(_env.WebRootPath, relative);
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }
        }
    }
}