namespace SmartClassroom.Core.Entities
{
    public class Student : BaseEntity
    {
        public int UserId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public User User { get; set; } = null!;
        public string Grade { get; set; } = string.Empty;
    }
}
