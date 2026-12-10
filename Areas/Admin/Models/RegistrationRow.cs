namespace clubmanager.Areas.Admin.Models
{
    public class RegistrationRow
    {
        public int RegistrationID { get; set; }
        public int EventID { get; set; }
        public string EventName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public string? Location { get; set; }
        public int UserID { get; set; }
        public string UserName { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool IsAttended { get; set; }
        public DateTime? AttendedDate { get; set; }
    }
}
