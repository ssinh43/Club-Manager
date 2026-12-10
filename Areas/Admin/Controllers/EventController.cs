using clubmanager.Models;
using clubmanager.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace clubmanager.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class EventController : Controller
    {
        private readonly DataContext _context;

        public EventController(DataContext context)
        {
            _context = context;
        }

        private IActionResult? RequireLogin()
        {
            if (!Functions.IsAdminLogin())
                return RedirectToAction("Index", "Login", new { area = "Admin" });
            return null;
        }

        // Danh sách sự kiện
        public async Task<IActionResult> Index()
        {
            var denied = RequireLogin();
            if (denied != null) return denied;

            var events = await _context.Events
                .OrderByDescending(x => x.StartDate)
                .ToListAsync();

            ViewBag.Counts = await _context.EventRegistrations
                .Where(r => r.Status == "Đã đăng ký")
                .GroupBy(r => r.EventID)
                .Select(g => new { EventID = g.Key, Total = g.Count() })
                .ToDictionaryAsync(x => x.EventID, x => x.Total);

            return View(events);
        }

        // Thêm mới
        [HttpGet]
        public IActionResult Create()
        {
            var denied = RequireLogin();
            if (denied != null) return denied;

            var start = DateTime.Now.AddDays(1);
            start = new DateTime(start.Year, start.Month, start.Day, start.Hour, 0, 0);

            return View(new tblEvent
            {
                StartDate = start,
                EndDate = start.AddHours(2),
                IsActive = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(tblEvent model)
        {
            var denied = RequireLogin();
            if (denied != null) return denied;

            Validate(model);
            if (!ModelState.IsValid) return View(model);

            model.EventID = 0;
            model.CreatedDate = DateTime.Now;

            _context.Events.Add(model);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Đã thêm sự kiện: " + model.EventName;
            return RedirectToAction(nameof(Index));
        }

        // Sửa
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var denied = RequireLogin();
            if (denied != null) return denied;

            var ev = await _context.Events.FindAsync(id);
            if (ev == null) return NotFound();

            return View(ev);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, tblEvent model)
        {
            var denied = RequireLogin();
            if (denied != null) return denied;

            var ev = await _context.Events.FindAsync(id);
            if (ev == null) return NotFound();

            Validate(model);
            if (!ModelState.IsValid)
            {
                model.EventID = id;
                return View(model);
            }

            ev.EventName = model.EventName;
            ev.Description = model.Description;
            ev.StartDate = model.StartDate;
            ev.EndDate = model.EndDate;
            ev.Location = model.Location;
            ev.MaxParticipants = model.MaxParticipants;
            ev.IsActive = model.IsActive;

            await _context.SaveChangesAsync();

            TempData["Message"] = "Đã cập nhật sự kiện: " + ev.EventName;
            return RedirectToAction(nameof(Index));
        }

        // Xóa (chỉ xóa khi chưa có ai đăng ký)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var denied = RequireLogin();
            if (denied != null) return denied;

            var ev = await _context.Events.FindAsync(id);
            if (ev == null) return NotFound();

            bool hasRegistration = await _context.EventRegistrations
                .AnyAsync(r => r.EventID == id);

            if (hasRegistration)
            {
                TempData["Message"] = "Sự kiện đã có người đăng ký nên không thể xóa. Hãy vào Sửa và bỏ chọn \"Hiển thị\" để ẩn sự kiện.";
                return RedirectToAction(nameof(Index));
            }

            _context.Events.Remove(ev);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Đã xóa sự kiện: " + ev.EventName;
            return RedirectToAction(nameof(Index));
        }

        private void Validate(tblEvent model)
        {
            if (string.IsNullOrWhiteSpace(model.EventName))
                ModelState.AddModelError("EventName", "Vui lòng nhập tên sự kiện.");

            if (model.EndDate < model.StartDate)
                ModelState.AddModelError("EndDate", "Thời gian kết thúc phải sau thời gian bắt đầu.");

            if (model.MaxParticipants.HasValue && model.MaxParticipants.Value < 1)
                ModelState.AddModelError("MaxParticipants", "Số lượng tối đa phải lớn hơn 0.");
        }
    }
}
