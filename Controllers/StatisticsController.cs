using clubmanager.Models;
using clubmanager.Utilities;
using clubmanager.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace clubmanager.Controllers;

public class StatisticsController(DataContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = HttpContext.Session.GetInt32(Functions.UserIdSessionKey);
        if (userId is not > 0)
            return RedirectToAction("Index", "Login");

        var memberships = await db.ClubMembers
            .AsNoTracking()
            .Where(member => member.UserId == userId)
            .OrderByDescending(member => member.JoinedOn)
            .Select(member => new MemberClubRowVm
            {
                ClubId = member.ClubId,
                ClubName = member.Club == null ? "Câu lạc bộ không tồn tại" : member.Club.Name,
                Role = member.Role,
                JoinedOn = member.JoinedOn
            })
            .ToListAsync();

        var requests = await db.JoinRequests
            .AsNoTracking()
            .Where(request => request.UserId == userId)
            .OrderByDescending(request => request.CreatedAt)
            .Select(request => new MemberJoinRequestRowVm
            {
                ClubName = request.Club == null ? "Câu lạc bộ không tồn tại" : request.Club.Name,
                CreatedAt = request.CreatedAt,
                Status = request.Status
            })
            .ToListAsync();

        var model = new MemberStatisticsVm
        {
            JoinedClubCount = memberships.Select(membership => membership.ClubId).Distinct().Count(),
            Clubs = memberships
                .GroupBy(membership => membership.ClubId)
                .Select(group => group.First())
                .ToList(),
            PendingRequests = await db.JoinRequests.CountAsync(request =>
                request.UserId == userId && request.Status == "Chờ duyệt"),
            ApprovedRequests = await db.JoinRequests.CountAsync(request =>
                request.UserId == userId && request.Status == "Đã duyệt"),
            RejectedRequests = await db.JoinRequests.CountAsync(request =>
                request.UserId == userId && request.Status == "Từ chối"),
            Requests = requests
        };

        return View(model);
    }
}
