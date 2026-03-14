namespace SmartClassroom.Core.Entities
{
    public class Notification : BaseEntity
    {
        public int UserId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public User User { get; set; } = null!;
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; } = false;
        public string Type { get; set; } = string.Empty; // AssignmentDue, ManualAlert, GradeUploaded
        public System.DateTime CreatedAt { get; set; } = System.DateTime.UtcNow;
    }
}
