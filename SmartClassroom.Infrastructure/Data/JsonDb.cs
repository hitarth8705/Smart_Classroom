using System.Text.Json;
using SmartClassroom.Core.Entities;

namespace SmartClassroom.Infrastructure.Data
{
    public class JsonDb
    {
        private readonly string _filePath = "classroom_data.json";
        private JsonData _data;

        public JsonDb()
        {
            Load();
        }

        private void Load()
        {
            if (File.Exists(_filePath))
            {
                var json = File.ReadAllText(_filePath);
                _data = JsonSerializer.Deserialize<JsonData>(json) ?? new JsonData();
            }
            else
            {
                _data = new JsonData();
            }
        }

        public void Save()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(_data, options);
            File.WriteAllText(_filePath, json);
        }

        public List<T> GetCollection<T>() where T : BaseEntity
        {
            if (typeof(T) == typeof(User)) return _data.Users.Cast<T>().ToList();
            if (typeof(T) == typeof(Student)) return _data.Students.Cast<T>().ToList();
            if (typeof(T) == typeof(Teacher)) return _data.Teachers.Cast<T>().ToList();
            if (typeof(T) == typeof(Assignment)) return _data.Assignments.Cast<T>().ToList();
            if (typeof(T) == typeof(Announcement)) return _data.Announcements.Cast<T>().ToList();
            if (typeof(T) == typeof(Attendance)) return _data.Attendances.Cast<T>().ToList();
            if (typeof(T) == typeof(Submission)) return _data.Submissions.Cast<T>().ToList();
            if (typeof(T) == typeof(Resource)) return _data.Resources.Cast<T>().ToList();
            if (typeof(T) == typeof(Notification)) return _data.Notifications.Cast<T>().ToList();
            
            return new List<T>();
        }

        public void UpdateCollection<T>(List<T> collection) where T : BaseEntity
        {
            if (typeof(T) == typeof(User)) _data.Users = collection.Cast<User>().ToList();
            else if (typeof(T) == typeof(Student)) _data.Students = collection.Cast<Student>().ToList();
            else if (typeof(T) == typeof(Teacher)) _data.Teachers = collection.Cast<Teacher>().ToList();
            else if (typeof(T) == typeof(Assignment)) _data.Assignments = collection.Cast<Assignment>().ToList();
            else if (typeof(T) == typeof(Announcement)) _data.Announcements = collection.Cast<Announcement>().ToList();
            else if (typeof(T) == typeof(Attendance)) _data.Attendances = collection.Cast<Attendance>().ToList();
            else if (typeof(T) == typeof(Submission)) _data.Submissions = collection.Cast<Submission>().ToList();
            else if (typeof(T) == typeof(Resource)) _data.Resources = collection.Cast<Resource>().ToList();
            else if (typeof(T) == typeof(Notification)) _data.Notifications = collection.Cast<Notification>().ToList();
        }

        public class JsonData
        {
            public List<User> Users { get; set; } = new();
            public List<Student> Students { get; set; } = new();
            public List<Teacher> Teachers { get; set; } = new();
            public List<Assignment> Assignments { get; set; } = new();
            public List<Announcement> Announcements { get; set; } = new();
            public List<Attendance> Attendances { get; set; } = new();
            public List<Submission> Submissions { get; set; } = new();
            public List<Resource> Resources { get; set; } = new();
            public List<Notification> Notifications { get; set; } = new();
        }
    }
}
