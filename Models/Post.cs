using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace clubmanager.Models
{
    [Table("tblPost")]
    public class Post
    {
        [Key]
        public long PostID { get; set; }

        [Required]
        [StringLength(300)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Abstract { get; set; }

        public string? Contents { get; set; }

        public string? Images { get; set; }

        [StringLength(300)]
        public string? Link { get; set; }

        [StringLength(150)]
        public string? Author { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        public int PostOrder { get; set; } = 0;

        public long? MenuID { get; set; }

        public virtual ICollection<tblPostChunk>? PostChunks { get; set; }
    }
}