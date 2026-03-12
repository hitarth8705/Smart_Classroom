namespace SmartClassroom.Core.Entities
{
    public class Teacher : BaseEntity
    {
        public int UserId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public User User { get; set; } = null!;
        public string Subject { get; set; } = string.Empty;
    }
}
