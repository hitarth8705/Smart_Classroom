using System;

namespace SmartClassroom.Core.Entities
{
    public class Assignment : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public int TeacherId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public Teacher Teacher { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
