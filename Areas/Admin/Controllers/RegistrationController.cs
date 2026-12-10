using System.Text;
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
        private const string Registered = "Đã đăng ký";
        private const string Cancelled = "Đã hủy";

        private readonly DataContext _context;

        public RegistrationController(DataContext context)
        {
            _context = context;
        }

        private IActionResult? RequireLogin()
        {
            if (!Functions.IsAdminLogin())
                return RedirectToAction("Index", "Login", new { area = "Admin" });
            return null;
        }

        // ===== Danh sách đăng ký: tìm kiếm, lọc, thống kê =====
        public async Task<IActionResult> Index(int? eventId, string? keyword, string? status)
        {
            var denied = RequireLogin();
            if (denied != null) return denied;

            var rows = await LoadRows(eventId, keyword, status);

            // Thống kê theo phạm vi sự kiện đang chọn (không phụ thuộc ô tìm kiếm)
            var scope = _context.EventRegistrations.AsQueryable();
            if (eventId.HasValue)
                scope = scope.Where(x => x.EventID == eventId.Value);

            ViewBag.Total = await scope.CountAsync();
            ViewBag.Active = await scope.CountAsync(x => x.Status == Registered);
            ViewBag.Cancelled = await scope.CountAsync(x => x.Status == Cancelled);
            ViewBag.Attended = await scope.CountAsync(x => x.IsAttended);

            ViewBag.Events = await _context.Events
                .OrderByDescending(x => x.StartDate)
                .ToListAsync();
            ViewBag.SelectedEventId = eventId;
            ViewBag.Keyword = keyword;
            ViewBag.Status = status;

            return View(rows);
        }

        // ===== Xuất CSV (mở bằng Excel) =====
        public async Task<IActionResult> ExportCsv(int? eventId, string? keyword, string? status)
        {
            var denied = RequireLogin();
            if (denied != null) return denied;

            var rows = await LoadRows(eventId, keyword, status);

            var sb = new StringBuilder();
            sb.AppendLine("STT,Người dùng,Sự kiện,Ngày diễn ra,Địa điểm,Ngày đăng ký,Trạng thái,Điểm danh");

            int stt = 1;
            foreach (var r in rows)
            {
                sb.AppendLine(string.Join(",",
                    stt++,
                    Csv(r.UserName),
                    Csv(r.EventName),
                    Csv(r.StartDate.ToString("dd/MM/yyyy HH:mm")),
                    Csv(r.Location),
                    Csv(r.RegistrationDate.ToString("dd/MM/yyyy HH:mm")),
                    Csv(r.Status),
                    Csv(r.IsAttended ? "Có mặt" : "")));
            }

            var bytes = Encoding.UTF8.GetPreamble()
                .Concat(Encoding.UTF8.GetBytes(sb.ToString()))
                .ToArray();

            return File(bytes, "text/csv; charset=utf-8", "danh-sach-dang-ky.csv");
        }

        // ===== Admin thêm đăng ký giúp người dùng =====
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var denied = RequireLogin();
            if (denied != null) return denied;

            await FillCreateLists();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int eventId, int userId)
        {
            var denied = RequireLogin();
            if (denied != null) return denied;

            var ev = await _context.Events.FirstOrDefaultAsync(x => x.EventID == eventId);
            var user = await _context.User.FirstOrDefaultAsync(x => x.UserID == userId);

            if (ev == null || user == null)
            {
                TempData["Error"] = "Vui lòng chọn người dùng và sự kiện.";
                return RedirectToAction(nameof(Create));
            }

            var old = await _context.EventRegistrations
                .FirstOrDefaultAsync(x => x.EventID == eventId && x.UserID == userId);

            if (old != null && old.Status == Registered)
            {
                TempData["Error"] = "Người dùng này đã đăng ký sự kiện này rồi.";
                return RedirectToAction(nameof(Create));
            }

            if (await IsFull(ev, old?.RegistrationID ?? 0))
            {
                TempData["Error"] = "Sự kiện đã đủ số lượng người tham gia.";
                return RedirectToAction(nameof(Create));
            }

            if (old != null)
            {
                old.Status = Registered;
                old.RegistrationDate = DateTime.Now;
                old.IsAttended = false;
                old.AttendedDate = null;
            }
            else
            {
                _context.EventRegistrations.Add(new tblEventRegistration
                {
                    EventID = eventId,
                    UserID = userId,
                    RegistrationDate = DateTime.Now,
                    Status = Registered
                });
            }

            await _context.SaveChangesAsync();

            TempData["Message"] = "Đã đăng ký cho " + (user.UserName ?? "người dùng") + " vào sự kiện " + ev.EventName;
            return RedirectToAction(nameof(Index), new { eventId });
        }

        // ===== Hủy đăng ký =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id, int? eventId, string? keyword, string? status)
        {
            var denied = RequireLogin();
            if (denied != null) return denied;

            var reg = await _context.EventRegistrations.FindAsync(id);
            if (reg == null) return NotFound();

            reg.Status = Cancelled;
            reg.IsAttended = false;
            reg.AttendedDate = null;
            await _context.SaveChangesAsync();

            TempData["Message"] = "Đã hủy đăng ký.";
            return RedirectToAction(nameof(Index), new { eventId, keyword, status });
        }

        // ===== Khôi phục đăng ký đã hủy =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int id, int? eventId, string? keyword, string? status)
        {
            var denied = RequireLogin();
            if (denied != null) return denied;

            var reg = await _context.EventRegistrations.FindAsync(id);
            if (reg == null) return NotFound();

            if (reg.Status != Cancelled)
            {
                TempData["Error"] = "Đăng ký này không ở trạng thái đã hủy.";
                return RedirectToAction(nameof(Index), new { eventId, keyword, status });
            }

            var ev = await _context.Events.FindAsync(reg.EventID);
            if (ev == null)
            {
                TempData["Error"] = "Sự kiện không còn tồn tại.";
                return RedirectToAction(nameof(Index), new { eventId, keyword, status });
            }

            if (await IsFull(ev, reg.RegistrationID))
            {
                TempData["Error"] = "Không thể khôi phục vì sự kiện đã đủ số lượng người tham gia.";
                return RedirectToAction(nameof(Index), new { eventId, keyword, status });
            }

            reg.Status = Registered;
            await _context.SaveChangesAsync();

            TempData["Message"] = "Đã khôi phục đăng ký.";
            return RedirectToAction(nameof(Index), new { eventId, keyword, status });
        }

        // ===== Hàm dùng chung =====
        private async Task<List<RegistrationRow>> LoadRows(int? eventId, string? keyword, string? status)
        {
            var query =
                from r in _context.EventRegistrations
                join e in _context.Events on r.EventID equals e.EventID
                select new { r, e };

            if (eventId.HasValue)
                query = query.Where(x => x.e.EventID == eventId.Value);

            switch (status)
            {
                case "active":
                    query = query.Where(x => x.r.Status == Registered);
                    break;
                case "cancelled":
                    query = query.Where(x => x.r.Status == Cancelled);
                    break;
                case "attended":
                    query = query.Where(x => x.r.IsAttended);
                    break;
                case "absent":
                    query = query.Where(x => x.r.Status == Registered && !x.r.IsAttended);
                    break;
            }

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
                Status = x.r.Status ?? "",
                IsAttended = x.r.IsAttended,
                AttendedDate = x.r.AttendedDate
            }).ToList();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var k = keyword.Trim();
                rows = rows.Where(x =>
                    x.UserName.Contains(k, StringComparison.OrdinalIgnoreCase) ||
                    x.EventName.Contains(k, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            return rows;
        }

        private async Task<bool> IsFull(tblEvent ev, int excludeRegistrationId)
        {
            if (!ev.MaxParticipants.HasValue) return false;

            int count = await _context.EventRegistrations.CountAsync(x =>
                x.EventID == ev.EventID &&
                x.Status == Registered &&
                x.RegistrationID != excludeRegistrationId);

            return count >= ev.MaxParticipants.Value;
        }

        private async Task FillCreateLists()
        {
            ViewBag.Events = await _context.Events
                .Where(x => x.IsActive)
                .OrderByDescending(x => x.StartDate)
                .ToListAsync();

            ViewBag.Users = await _context.User
                .Where(u => u.UserID != null && u.IsActive != false)
                .OrderBy(u => u.UserName)
                .ToListAsync();
        }

        private static string Csv(string? value)
        {
            value ??= "";
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}
