using System;

namespace SmartClassroom.Core.Entities
{
    public class Announcement : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public int TeacherId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public Teacher Teacher { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
