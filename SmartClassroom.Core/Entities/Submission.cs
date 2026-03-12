using System;

namespace SmartClassroom.Core.Entities
{
    public class Submission : BaseEntity
    {
        public int AssignmentId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public Assignment Assignment { get; set; } = null!;
        public int StudentId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public Student Student { get; set; } = null!;
        public string Content { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
        public string Grade { get; set; } = string.Empty;
        public string Status { get; set; } = "Submitted"; // Submitted, Graded
    }
}
