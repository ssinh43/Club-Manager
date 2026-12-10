using clubmanager.Areas.Admin.Filters;
using clubmanager.Models;
using clubmanager.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace clubmanager.Areas.Admin.Controllers;

[Area("Admin")]
[ClubAdminSession]
public class StatisticsController(DataContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var eventsTableAvailable = await db.Database
            .SqlQueryRaw<int>("SELECT CASE WHEN OBJECT_ID(N'dbo.Events', N'U') IS NULL THEN 0 ELSE 1 END AS [Value]")
            .SingleAsync() == 1;

        var model = new AdminStatisticsVm
        {
            TotalClubs = await db.Clubs.CountAsync(),
            ActiveClubs = await db.Clubs.CountAsync(club => club.Status == "Hoạt động"),
            PendingRequests = await db.JoinRequests.CountAsync(request => request.Status == "Chờ duyệt"),
            ApprovedRequests = await db.JoinRequests.CountAsync(request => request.Status == "Đã duyệt"),
            RejectedRequests = await db.JoinRequests.CountAsync(request => request.Status == "Từ chối"),
            TotalEvents = eventsTableAvailable ? await db.Events.CountAsync() : 0,
            EventsTableAvailable = eventsTableAvailable,
            Clubs = await db.Clubs
                .AsNoTracking()
                .OrderBy(club => club.Name)
                .Select(club => new ClubStatisticsRowVm
                {
                    Id = club.Id,
                    Name = club.Name,
                    Status = club.Status,
                    MemberCount = db.ClubMembers.Count(member => member.ClubId == club.Id),
                    Capacity = club.Capacity,
                    PendingRequests = db.JoinRequests.Count(request =>
                        request.ClubId == club.Id && request.Status == "Chờ duyệt")
                })
                .ToListAsync()
        };

        return View(model);
    }
}
