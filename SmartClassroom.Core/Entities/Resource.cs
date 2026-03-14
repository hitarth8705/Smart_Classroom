namespace SmartClassroom.Core.Entities
{
    public class Resource : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // PDF, Link, Document, etc.
        public string Subject { get; set; } = string.Empty;
        public int TeacherId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public Teacher Teacher { get; set; } = null!;
        public System.DateTime CreatedAt { get; set; } = System.DateTime.UtcNow;
    }
}
