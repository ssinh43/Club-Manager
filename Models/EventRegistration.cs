namespace clubmanager.Models
{
    public class EventRegistration
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public int UserId { get; set; }
        public DateTime RegisteredAt { get; set; } = DateTime.Now;

        // Phần đăng ký / điểm danh
        public string? Status { get; set; } = "Đã đăng ký";
        public bool IsAttended { get; set; }
        public DateTime? AttendedDate { get; set; }
    }
}