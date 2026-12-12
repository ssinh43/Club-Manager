namespace clubmanager.Models
{
    // Dữ liệu một dòng ở trang "Điểm danh của tôi"
    public class MyAttendanceItem
    {
        public int RegistrationID { get; set; }
        public int EventID { get; set; }
        public string EventName { get; set; } = string.Empty;
        public DateTime? EventDate { get; set; }
        public string? Location { get; set; }
        public bool IsAttended { get; set; }
        public DateTime? AttendedDate { get; set; }

        // Đang trong thời gian cho phép bấm điểm danh
        public bool CanCheckIn { get; set; }

        // Lý do chưa điểm danh được (chưa đến giờ, hết giờ...)
        public string Hint { get; set; } = string.Empty;
    }
}
