using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace clubmanager.Models
{
    [Table("EventRegistrations")]
    public class EventRegistration
    {
        public int Id { get; set; }

        public int EventId { get; set; }

        public int UserId { get; set; }

        public DateTime RegisteredAt { get; set; } = DateTime.Now;

        [StringLength(50)]
        public string Status { get; set; } = "Đã đăng ký";

        public bool IsAttended { get; set; } = false;

        public DateTime? AttendedDate { get; set; }
    }
}