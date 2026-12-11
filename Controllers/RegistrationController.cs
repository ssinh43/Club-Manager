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

        // ===== Điểm danh phía người dùng =====
        // Cho điểm danh từ 30 phút trước giờ bắt đầu đến 3 giờ sau giờ bắt đầu
        // (bảng Event chưa có giờ kết thúc nên dùng khoảng này)
        private static readonly TimeSpan CheckInOpenBefore = TimeSpan.FromMinutes(30);
        private static readonly TimeSpan CheckInOpenAfter = TimeSpan.FromHours(3);

        private static bool IsCheckInOpen(DateTime? eventDate)
        {
            if (!eventDate.HasValue) return false;
            var now = DateTime.Now;
            return now >= eventDate.Value - CheckInOpenBefore
                && now <= eventDate.Value + CheckInOpenAfter;
        }

        private static string BuildCheckInHint(MyAttendanceItem item)
        {
            if (item.IsAttended) return "";
            if (!item.EventDate.HasValue)
                return "Sự kiện chưa có thời gian, vui lòng liên hệ ban quản lý để điểm danh.";

            var now = DateTime.Now;
            var open = item.EventDate.Value - CheckInOpenBefore;
            var close = item.EventDate.Value + CheckInOpenAfter;

            if (now < open)
                return "Điểm danh mở lúc " + open.ToString("HH:mm dd/MM/yyyy");
            if (now > close)
                return "Đã hết thời gian điểm danh";
            return "";
        }

        // Trang điểm danh của tôi
        public async Task<IActionResult> Attendance()
        {
            int userID = GetCurrentUserId();

            if (userID <= 0)
            {
                return RedirectToAction("Index", "Login");
            }

            var rows = await (
                from r in _context.EventRegistrations
                join e in _context.Events
                    on r.EventId equals e.Id
                where r.UserId == userID && r.Status == "Đã đăng ký"
                orderby e.EventDate descending
                select new { r, e }
            ).ToListAsync();

            var items = rows.Select(x =>
            {
                var item = new MyAttendanceItem
                {
                    RegistrationID = x.r.Id,
                    EventID = x.e.Id,
                    EventName = x.e.EventName,
                    EventDate = x.e.EventDate,
                    Location = x.e.Location,
                    IsAttended = x.r.IsAttended,
                    AttendedDate = x.r.AttendedDate
                };
                item.CanCheckIn = !item.IsAttended && IsCheckInOpen(item.EventDate);
                item.Hint = BuildCheckInHint(item);
                return item;
            }).ToList();

            return View(items);
        }

        // Người dùng bấm nút điểm danh
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckIn(int id)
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

            if (registration.IsAttended)
            {
                TempData["Message"] = "Bạn đã điểm danh sự kiện này rồi!";
                return RedirectToAction(nameof(Attendance));
            }

            var ev = await _context.Events
                .FirstOrDefaultAsync(x => x.Id == registration.EventId);

            if (ev == null || !IsCheckInOpen(ev.EventDate))
            {
                TempData["Message"] = "Chưa đến giờ điểm danh hoặc đã hết thời gian điểm danh.";
                return RedirectToAction(nameof(Attendance));
            }

            registration.IsAttended = true;
            registration.AttendedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["Message"] = "Điểm danh thành công!";

            return RedirectToAction(nameof(Attendance));
        }
    }
}