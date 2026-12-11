using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using clubmanager.Models;

namespace clubmanager.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AttendanceController : Controller
    {
        private readonly DataContext _context;

        public AttendanceController(DataContext context)
        {
            _context = context;
        }

        // GET: /Admin/Attendance?eventId=3
        public async Task<IActionResult> Index(int? eventId)
        {
            var events = await _context.Events
                .OrderByDescending(e => e.EventDate)
                .ToListAsync();

            ViewBag.Events = events;

            if (!events.Any())
            {
                return View(new List<AdminAttendanceRow>());
            }

            int selectedEventId = eventId ?? events.First().Id;
            var selectedEvent = events.FirstOrDefault(e => e.Id == selectedEventId) ?? events.First();
            ViewBag.SelectedEvent = selectedEvent;

            var attendees = await (
                from r in _context.EventRegistrations
                join u in _context.User on r.UserId equals u.UserID
                where r.EventId == selectedEvent.Id
                orderby r.RegisteredAt
                select new AdminAttendanceRow
                {
                    RegistrationId = r.Id,
                    UserId = u.UserID ?? 0,
                    FullName = u.Email ?? $"User #{u.UserID ?? r.UserId}",
                    Email = u.Email,
                    RegisteredAt = r.RegisteredAt,
                    Status = r.Status,
                    IsAttended = r.IsAttended,
                    AttendedDate = r.AttendedDate
                }
            ).ToListAsync();

            ViewBag.TotalRegistered = attendees.Count;
            ViewBag.TotalAttended = attendees.Count(x => x.IsAttended);

            return View(attendees);
        }

        // POST: /Admin/Attendance/ToggleCheckIn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleCheckIn(int registrationId, int eventId)
        {
            var reg = await _context.EventRegistrations.FindAsync(registrationId);
            if (reg != null)
            {
                reg.IsAttended = !reg.IsAttended;
                reg.AttendedDate = reg.IsAttended ? DateTime.Now : null;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index), new { eventId });
        }
    }

    public class AdminAttendanceRow
    {
        public int RegistrationId { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public DateTime RegisteredAt { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool IsAttended { get; set; }
        public DateTime? AttendedDate { get; set; }
    }
}