using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using clubmanager.Models;
using clubmanager.Utilities;

namespace clubmanager.Controllers
{
    public class RegistrationController : Controller
    {
        private readonly DataContext _context;

        public RegistrationController(DataContext context)
        {
            _context = context;
        }

        // Lấy id người dùng đang đăng nhập (cùng cách với EventController trên main)
        private int GetCurrentUserId() =>
            HttpContext.Session.GetInt32(Functions.UserIdSessionKey) ?? 0;

        // Đăng ký sự kiện
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(int eventID)
        {
            int userID = GetCurrentUserId();

            if (userID <= 0)
            {
                return RedirectToAction("Index", "Login");
            }

            var ev = await _context.Events
                .FirstOrDefaultAsync(x => x.Id == eventID);

            if (ev == null)
            {
                TempData["Message"] = "Sự kiện không tồn tại!";
                return RedirectToAction("Index", "Event");
            }

            if (ev.EventDate.HasValue && ev.EventDate.Value <= DateTime.Now)
            {
                TempData["Message"] = "Sự kiện đã bắt đầu hoặc đã kết thúc!";
                return RedirectToAction("Index", "Event");
            }

            var oldRegistration = await _context.EventRegistrations
                .FirstOrDefaultAsync(x =>
                    x.EventId == eventID &&
                    x.UserId == userID);

            if (oldRegistration != null &&
                oldRegistration.Status == "Đã đăng ký")
            {
                TempData["Message"] = "Bạn đã đăng ký sự kiện này rồi!";

                return RedirectToAction("Details", "Event",
                    new { id = eventID });
            }

            // Bảng Event chưa có MaxParticipants nên tạm thời chưa giới hạn số lượng.

            if (oldRegistration != null)
            {
                oldRegistration.Status = "Đã đăng ký";
                oldRegistration.RegisteredAt = DateTime.Now;
            }
            else
            {
                var registration = new EventRegistration
                {
                    EventId = eventID,
                    UserId = userID,
                    RegisteredAt = DateTime.Now,
                    Status = "Đã đăng ký"
                };

                _context.EventRegistrations.Add(registration);
            }

            await _context.SaveChangesAsync();

            TempData["Message"] = "Đăng ký sự kiện thành công!";

            return RedirectToAction("My");
        }

        // Danh sách sự kiện người dùng đã đăng ký
        public async Task<IActionResult> My()
        {
            int userID = GetCurrentUserId();

            if (userID <= 0)
            {
                return RedirectToAction("Index", "Login");
            }

            var registrations = await (
                from r in _context.EventRegistrations
                join e in _context.Events
                    on r.EventId equals e.Id
                where r.UserId == userID
                select new RegistrationViewModel
                {
                    RegistrationID = r.Id,
                    EventID = r.EventId,
                    EventName = e.EventName,
                    StartDate = e.EventDate ?? DateTime.MinValue,
                    Location = e.Location,
                    RegistrationDate = r.RegisteredAt,
                    Status = r.Status ?? ""
                }
            ).ToListAsync();

            return View(registrations);
        }

        // Hủy đăng ký sự kiện
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            int userID = GetCurrentUserId();

            if (userID <= 0)
            {
                return RedirectToAction("Index", "Login");
            }

            var registration = await _context.EventRegistrations
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.UserId == userID &&
                    x.Status == "Đã đăng ký");

            if (registration == null)
            {
                return NotFound();
            }

            var ev = await _context.Events
                .FirstOrDefaultAsync(x => x.Id == registration.EventId);

            if (ev == null || (ev.EventDate.HasValue && ev.EventDate.Value <= DateTime.Now))
            {
                TempData["Message"] =
                    "Không thể hủy đăng ký vì sự kiện đã bắt đầu!";

                return RedirectToAction("My");
            }

            registration.Status = "Đã hủy";

            await _context.SaveChangesAsync();

            TempData["Message"] = "Hủy đăng ký thành công!";

            return RedirectToAction("My");
        }
    }
}