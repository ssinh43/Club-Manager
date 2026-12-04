using clubmanager.Areas.Admin.Models;
using clubmanager.Models;
using clubmanager.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace clubmanager.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RegistrationController : Controller
    {
        private readonly DataContext _context;

        public RegistrationController(DataContext context)
        {
            _context = context;
        }

        // Danh sách tất cả đăng ký (có thể lọc theo sự kiện)
        public async Task<IActionResult> Index(int? eventId)
        {
            if (!Functions.IsAdminLogin())
                return RedirectToAction("Index", "Login", new { area = "Admin" });

            var query =
                from r in _context.EventRegistrations
                join e in _context.Events on r.EventID equals e.EventID
                select new { r, e };

            if (eventId.HasValue)
                query = query.Where(x => x.e.EventID == eventId.Value);

            var raw = await query
                .OrderByDescending(x => x.r.RegistrationDate)
                .ToListAsync();

            var users = await _context.User
                .Where(u => u.UserID != null)
                .ToDictionaryAsync(u => u.UserID!.Value, u => u.UserName ?? "");

            var rows = raw.Select(x => new RegistrationRow
            {
                RegistrationID = x.r.RegistrationID,
                EventID = x.e.EventID,
                EventName = x.e.EventName ?? "",
                StartDate = x.e.StartDate,
                Location = x.e.Location,
                UserID = x.r.UserID,
                UserName = users.TryGetValue(x.r.UserID, out var name) && name != ""
                    ? name
                    : "Người dùng #" + x.r.UserID,
                RegistrationDate = x.r.RegistrationDate,
                Status = x.r.Status ?? ""
            }).ToList();

            ViewBag.Events = await _context.Events
                .OrderByDescending(x => x.StartDate)
                .ToListAsync();
            ViewBag.SelectedEventId = eventId;

            return View(rows);
        }

        // Admin hủy một đăng ký
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id, int? eventId)
        {
            if (!Functions.IsAdminLogin())
                return RedirectToAction("Index", "Login", new { area = "Admin" });

            var reg = await _context.EventRegistrations.FindAsync(id);
            if (reg == null) return NotFound();

            reg.Status = "Đã hủy";
            await _context.SaveChangesAsync();

            TempData["Message"] = "Đã hủy đăng ký.";
            return RedirectToAction(nameof(Index), new { eventId });
        }
    }
}
