using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WatchStore.Models;

namespace WatchStore.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly WatchDbContext _context;

        public static readonly string[] Statuses = { "Pending", "Confirmed", "Shipped", "Delivered", "Cancelled" };

        public OrdersController(WatchDbContext context)
        {
            _context = context;
        }

        private int? CurrentUserId =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

        // GET: Orders/Create?watchId=3
        [HttpGet]
        public async Task<IActionResult> Create(int? watchId)
        {
            if (watchId == null) return NotFound();

            var watch = await _context.Watches.FindAsync(watchId);
            if (watch == null) return NotFound();

            ViewData["Watch"] = watch;
            return View(new CheckoutViewModel
            {
                WatchID = watch.WatchID,
                CustomerName = User.Identity?.Name ?? string.Empty
            });
        }

        // POST: Orders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CheckoutViewModel model)
        {
            var watch = await _context.Watches.FindAsync(model.WatchID);
            if (watch == null) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewData["Watch"] = watch;
                return View(model);
            }

            var order = new Order
            {
                UserID = CurrentUserId,
                WatchID = watch.WatchID,
                WatchTitle = $"{watch.Brand} {watch.ModelName}",
                Quantity = model.Quantity,
                UnitPrice = watch.Price,
                TotalPrice = watch.Price * model.Quantity,
                CustomerName = model.CustomerName.Trim(),
                Phone = model.Phone.Trim(),
                Address = model.Address.Trim(),
                City = model.City.Trim(),
                Notes = string.IsNullOrWhiteSpace(model.Notes) ? null : model.Notes.Trim(),
                Status = "Pending",
                OrderDate = DateTime.Now
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Your order has been placed successfully!";
            return RedirectToAction(nameof(Details), new { id = order.OrderID });
        }

        // GET: Orders/MyOrders
        public async Task<IActionResult> MyOrders()
        {
            var uid = CurrentUserId;
            var orders = await _context.Orders
                .Where(o => o.UserID == uid)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
            return View(orders);
        }

        // GET: Orders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var order = await _context.Orders
                .Include(o => o.Watch)
                .FirstOrDefaultAsync(o => o.OrderID == id);
            if (order == null) return NotFound();

            if (!User.IsInRole("Admin") && order.UserID != CurrentUserId) return NotFound();

            return View(order);
        }

        // POST: Orders/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();

            if (!User.IsInRole("Admin") && order.UserID != CurrentUserId) return NotFound();

            if (order.Status != "Pending")
            {
                TempData["Error"] = "Only pending orders can be cancelled.";
                return RedirectToAction(nameof(Details), new { id });
            }

            order.Status = "Cancelled";
            await _context.SaveChangesAsync();

            TempData["Message"] = "Order cancelled.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: Orders/Manage (admin)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Manage(string? status)
        {
            var query = _context.Orders.AsQueryable();

            if (!string.IsNullOrEmpty(status) && Statuses.Contains(status))
            {
                query = query.Where(o => o.Status == status);
            }

            ViewData["Status"] = status;
            return View(await query.OrderByDescending(o => o.OrderDate).ToListAsync());
        }

        // POST: Orders/UpdateStatus (admin)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();

            if (!Statuses.Contains(status))
            {
                TempData["Error"] = "Invalid status.";
                return RedirectToAction(nameof(Manage));
            }

            order.Status = status;
            await _context.SaveChangesAsync();

            TempData["Message"] = $"Order #{order.OrderID} is now {status}.";
            return RedirectToAction(nameof(Manage));
        }
    }
}