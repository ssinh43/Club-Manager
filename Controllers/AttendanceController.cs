using Microsoft.AspNetCore.Mvc;
using clubmanager.Models;
using clubmanager.Utilities;

namespace clubmanager.Controllers
{
    public class AttendanceController : Controller
    {
        private readonly DataContext _context;

        public AttendanceController(DataContext context)
        {
            _context = context;
        }

        private int? GetCurrentUserId() => HttpContext.Session.GetInt32(Functions.UserIdSessionKey);

        public IActionResult History()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return RedirectToAction("Index", "Login");

            // TODO: Thay bằng DbSet điểm danh thật trong DataContext nếu có (ví dụ _context.Attendances...)
            var records = new List<object>();
            return View(records);
        }
    }
}