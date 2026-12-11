using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using clubmanager.Models;
using clubmanager.Utilities;

namespace clubmanager.Controllers
{
    // Trang điểm danh dành cho người dùng: /Attendance
    public class AttendanceController : Controller
    {
        // Cho phép điểm danh từ 60 phút trước giờ bắt đầu đến 3 giờ sau giờ bắt đầu.
        // Muốn đổi khoảng thời gian thì sửa hai hằng số này.
        private const int OpenBeforeMinutes = 60;
        private const int CloseAfterHours = 3;

        private const string Registered = "Đã đăng ký";

        private readonly DataContext _context;

        public AttendanceController(DataContext context)
        {
            _context = context;
        }

        // Lấy Id người dùng đang đăng nhập (cùng cách với RegistrationController)
        private int GetCurrentUserId() =>
            HttpContext.Session.GetInt32(Functions.UserIdSessionKey) ?? 0;

        // Dùng chung cho trang danh sách và nút điểm danh để hai nơi không bị lệch nhau
        private static (DateTime OpenAt, DateTime CloseAt) GetWindow(DateTime eventDate)
        {
            return (eventDate.AddMinutes(-OpenBeforeMinutes), eventDate.AddHours(CloseAfterHours));
        }

        // Trang "Điểm danh của tôi"
        public async Task<IActionResult> Index()
        {
            int userID = GetCurrentUserId();

            if (userID <= 0)
            {
                return RedirectToAction("Index", "Login");
            }

            var items = await (
                from r in _context.EventRegistrations
                join e in _context.Events
                    on r.EventId equals e.Id
                where r.UserId == userID && r.Status == Registered
                orderby e.EventDate descending
                select new MyAttendanceItem
                {
                    RegistrationID = r.Id,
                    EventID = r.EventId,
                    EventName = e.EventName,
                    EventDate = e.EventDate,
                    Location = e.Location,
                    IsAttended = r.IsAttended,
                    AttendedDate = r.AttendedDate
                }
            ).ToListAsync();

            var now = DateTime.Now;

            foreach (var item in items)
            {
                if (item.IsAttended)
                {
                    item.Hint = "Đã điểm danh";
                    continue;
                }

                if (!item.EventDate.HasValue)
                {
                    item.Hint = "Sự kiện chưa có thời gian";
                    continue;
                }

                var (openAt, closeAt) = GetWindow(item.EventDate.Value);

                if (now < openAt)
                {
                    item.Hint = "Mở điểm danh lúc " + openAt.ToString("dd/MM/yyyy HH:mm");
                }
                else if (now > closeAt)
                {
                    item.Hint = "Đã hết giờ điểm danh";
                }
                else
                {
                    item.CanCheckIn = true;
                    item.Hint = "Đang mở điểm danh";
                }
            }

            return View(items);
        }

        // Hỗ trợ truy cập /Attendance/History nếu có link cũ trỏ tới đây
        public IActionResult History()
        {
            return RedirectToAction(nameof(Index));
        }

        // Người dùng bấm nút điểm danh. Điều kiện được kiểm tra lại ở đây,
        // không tin vào dữ liệu hiển thị trên trang.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckIn(int id)
        {
            int userID = GetCurrentUserId();

            if (userID <= 0)
            {
                return RedirectToAction("Index", "Login");
            }

            var reg = await _context.EventRegistrations
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.UserId == userID &&
                    x.Status == Registered);

            if (reg == null)
            {
                return NotFound();
            }

            if (reg.IsAttended)
            {
                TempData["Message"] = "Bạn đã điểm danh sự kiện này rồi.";
                return RedirectToAction(nameof(Index));
            }

            var ev = await _context.Events.FirstOrDefaultAsync(x => x.Id == reg.EventId);

            if (ev == null || !ev.EventDate.HasValue)
            {
                TempData["Error"] = "Sự kiện chưa có thời gian nên chưa thể điểm danh.";
                return RedirectToAction(nameof(Index));
            }

            var now = DateTime.Now;
            var (openAt, closeAt) = GetWindow(ev.EventDate.Value);

            if (now < openAt)
            {
                TempData["Error"] = "Chưa đến giờ điểm danh. Bạn có thể điểm danh từ " + openAt.ToString("dd/MM/yyyy HH:mm") + ".";
                return RedirectToAction(nameof(Index));
            }

            if (now > closeAt)
            {
                TempData["Error"] = "Đã hết thời gian điểm danh sự kiện này.";
                return RedirectToAction(nameof(Index));
            }

            reg.IsAttended = true;
            reg.AttendedDate = now;
            await _context.SaveChangesAsync();

            TempData["Message"] = "Điểm danh thành công sự kiện: " + ev.EventName;
            return RedirectToAction(nameof(Index));
        }
    }
}