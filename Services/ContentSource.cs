using clubmanager.Models;
using Microsoft.EntityFrameworkCore;

namespace clubmanager.Services;

public record ContentItem(long Id, string Title, string? Abstract, string? Contents);

public static class ContentSource
{
    public static IQueryable<ContentItem> Query(DataContext db) =>
        db.Clubs.AsNoTracking()
            .Where(c => c.Status == "Hoạt động")
            .Select(c => new ContentItem(
                (long)c.Id,
                c.Name + " (" + c.Code + ") - " + c.Sport,
                c.Description,
                "Câu lạc bộ: " + c.Name + " (Mã: " + c.Code + ")\n" +
                "Môn thể thao: " + c.Sport + "\n" +
                "Trạng thái: " + c.Status + "\n" +
                "Giới thiệu: " + (c.Description ?? "") + "\n" +
                "Địa điểm sinh hoạt: " + (c.Location ?? "Chưa cập nhật") + "\n" +
                "Lịch sinh hoạt: " + (c.Schedule ?? "Chưa cập nhật") + "\n" +
                "Sức chứa tối đa: " + c.Capacity + " thành viên\n" +
                "Ngày thành lập: " + c.FoundedOn.ToString("dd/MM/yyyy")
            ));

    public static string Url(string title, long id) => $"/Clubs/Details/{id}";
}