using clubmanager.Areas.Admin.Models;
using clubmanager.Models;
using clubmanager.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace clubmanager.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AttendanceController : Controller
    {
        private const string Registered = "Đã đăng ký";

        private readonly DataContext _context;

        public AttendanceController(DataContext context)
        {
            _context = context;
        }

        private IActionResult? RequireLogin()
        {
            if (!Functions.IsAdminLogin())
                return RedirectToAction("Index", "Login", new { area = "Admin" });
            return null;
        }

        // Chọn sự kiện và xem danh sách người đã đăng ký để điểm danh
        public async Task<IActionResult> Index(int? eventId)
        {
            var denied = RequireLogin();
            if (denied != null) return denied;

            var events = await _context.Events
                .OrderByDescending(x => x.EventDate)
                .ToListAsync();

            ViewBag.Events = events;
            ViewBag.SelectedEventId = eventId;

            var rows = new List<RegistrationRow>();

            if (eventId.HasValue)
            {
                var ev = events.FirstOrDefault(x => x.Id == eventId.Value);
                if (ev != null)
                {
                    ViewBag.EventName = ev.EventName;
                    ViewBag.EventStart = ev.EventDate;

                    var regs = await _context.EventRegistrations
                        .Where(r => r.EventId == ev.Id && r.Status == Registered)
                        .OrderBy(r => r.RegisteredAt)
                        .ToListAsync();

                    var users = await _context.User
                        .Where(u => u.UserID != null)
                        .ToDictionaryAsync(u => u.UserID!.Value, u => u.UserName ?? "");

                    rows = regs.Select(r => new RegistrationRow
                    {
                        RegistrationID = r.Id,
                        EventID = r.EventId,
                        EventName = ev.EventName ?? "",
                        StartDate = ev.EventDate ?? DateTime.MinValue,
                        UserID = r.UserId,
                        UserName = users.TryGetValue(r.UserId, out var name) && name != ""
                            ? name
                            : "Người dùng #" + r.UserId,
                        RegistrationDate = r.RegisteredAt,
                        Status = r.Status ?? "",
                        IsAttended = r.IsAttended,
                        AttendedDate = r.AttendedDate
                    }).ToList();
                }
            }

            return View(rows);
        }

        // Lưu điểm danh: những người được tick là có mặt, còn lại là vắng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(int eventId, int[]? attendedIds)
        {
            var denied = RequireLogin();
            if (denied != null) return denied;

            var present = new HashSet<int>(attendedIds ?? Array.Empty<int>());

            var regs = await _context.EventRegistrations
                .Where(r => r.EventId == eventId && r.Status == Registered)
                .ToListAsync();

            foreach (var r in regs)
            {
                bool isPresent = present.Contains(r.Id);

                if (isPresent && !r.IsAttended)
                {
                    r.IsAttended = true;
                    r.AttendedDate = DateTime.Now;
                }
                else if (!isPresent && r.IsAttended)
                {
                    r.IsAttended = false;
                    r.AttendedDate = null;
                }
            }

            await _context.SaveChangesAsync();

            TempData["Message"] = "Đã lưu điểm danh: " + regs.Count(r => r.IsAttended) + "/" + regs.Count + " người có mặt.";
            return RedirectToAction(nameof(Index), new { eventId });
        }
    }
}