using System;

namespace SmartClassroom.Core.Entities
{
    public class Attendance : BaseEntity
    {
        public int StudentId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public Student Student { get; set; } = null!;
        public DateTime Date { get; set; }
        public bool IsPresent { get; set; }
        public int MarkedById { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public Teacher MarkedBy { get; set; } = null!;
    }
}
