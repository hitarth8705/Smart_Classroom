using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClassroom.API.DTOs;
using SmartClassroom.Core.Entities;
using SmartClassroom.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartClassroom.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AttendanceController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public AttendanceController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AttendanceDto>>> GetAttendance()
        {
            var userId = int.Parse(User.Claims.FirstOrDefault(c => c.Type == "userId")?.Value ?? "0");
            var role = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Role)?.Value;

            var attendance = await _unitOfWork.Repository<Attendance>().GetAllAsync();

            var students = await _unitOfWork.Repository<Student>().GetAllAsync();
            var users = await _unitOfWork.Repository<User>().GetAllAsync();

            if (role == "Student")
            {
                var student = students.FirstOrDefault(s => s.UserId == userId);
                if (student == null) return BadRequest("Student not found");
                
                attendance = attendance.Where(a => a.StudentId == student.Id).ToList();
            }

            return Ok(attendance.Select(a => {
                var student = students.FirstOrDefault(s => s.Id == a.StudentId);
                var user = student != null ? users.FirstOrDefault(u => u.Id == student.UserId) : null;

                return new AttendanceDto
                {
                    StudentId = a.StudentId,
                    Date = a.Date,
                    IsPresent = a.IsPresent,
                    StudentName = user?.FullName ?? "Unknown Student"
                };
            }));
        }

        [HttpPost]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> MarkAttendance(IEnumerable<AttendanceDto> attendanceDtos)
        {
            var userId = int.Parse(User.Claims.FirstOrDefault(c => c.Type == "userId")?.Value ?? "0");
            var teachers = await _unitOfWork.Repository<Teacher>().GetAllAsync();
            var teacher = teachers.FirstOrDefault(t => t.UserId == userId);
            
            if (teacher == null) return BadRequest("Teacher not found");

            foreach (var dto in attendanceDtos)
            {
                var attendance = new Attendance
                {
                    StudentId = dto.StudentId,
                    Date = dto.Date,
                    IsPresent = dto.IsPresent,
                    MarkedById = teacher.Id
                };
                _unitOfWork.Repository<Attendance>().Add(attendance);
            }

            await _unitOfWork.Complete();
            return Ok();
        }
    }
}
