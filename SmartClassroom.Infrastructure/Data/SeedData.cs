using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using SmartClassroom.Core.Entities;
using SmartClassroom.Core.Enums;
using System.Linq;
using System.Threading.Tasks;

namespace SmartClassroom.Infrastructure.Data
{
    public static class SeedData
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            if (await context.Users.AnyAsync()) return;

            var teacherUser = new User
            {
                Username = "teacher",
                FullName = "John Doe",
                Email = "teacher@school.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password"),
                Role = UserRole.Teacher
            };

            var studentUser = new User
            {
                Username = "student",
                FullName = "Jane Smith",
                Email = "student@school.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password"),
                Role = UserRole.Student
            };

            context.Users.Add(teacherUser);
            context.Users.Add(studentUser);
            await context.SaveChangesAsync();

            var teacher = new Teacher { UserId = teacherUser.Id, Subject = "Mathematics" };
            var student = new Student { UserId = studentUser.Id, Grade = "10th Grade" };

            context.Teachers.Add(teacher);
            context.Students.Add(student);
            await context.SaveChangesAsync();
        }

        public static async Task SeedJsonAsync(JsonDb db)
        {
            var users = db.GetCollection<User>();
            if (users.Any()) return;

            var teacherUser = new User
            {
                Id = 1,
                Username = "teacher",
                FullName = "John Doe",
                Email = "teacher@school.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password"),
                Role = UserRole.Teacher
            };

            var studentUser = new User
            {
                Id = 2,
                Username = "student",
                FullName = "Jane Smith",
                Email = "student@school.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password"),
                Role = UserRole.Student
            };

            users.Add(teacherUser);
            users.Add(studentUser);
            db.UpdateCollection(users);

            var teachers = db.GetCollection<Teacher>();
            teachers.Add(new Teacher { Id = 1, UserId = teacherUser.Id, Subject = "Mathematics" });
            db.UpdateCollection(teachers);

            var students = db.GetCollection<Student>();
            students.Add(new Student { Id = 1, UserId = studentUser.Id, Grade = "10th Grade" });
            db.UpdateCollection(students);

            db.Save();
        }
    }
}
