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
    public class AssignmentsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public AssignmentsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AssignmentDto>>> GetAssignments()
        {
            var assignments = await _unitOfWork.Repository<Assignment>().GetAllAsync();
            return Ok(assignments.Select(a => new AssignmentDto
            {
                Id = a.Id,
                Title = a.Title,
                Description = a.Description,
                DueDate = a.DueDate,
                TeacherId = a.TeacherId
            }));
        }

        [HttpPost]
        [Authorize(Roles = "Teacher")]
        public async Task<ActionResult<AssignmentDto>> CreateAssignment(AssignmentDto assignmentDto)
        {
            var userId = int.Parse(User.Claims.FirstOrDefault(c => c.Type == "userId")?.Value ?? "0");
            var teachers = await _unitOfWork.Repository<Teacher>().GetAllAsync();
            var teacher = teachers.FirstOrDefault(t => t.UserId == userId);
            
            if (teacher == null) return BadRequest("Teacher not found");

            var assignment = new Assignment
            {
                Title = assignmentDto.Title,
                Description = assignmentDto.Description,
                DueDate = assignmentDto.DueDate,
                TeacherId = teacher.Id,
                CreatedAt = System.DateTime.UtcNow
            };

            _unitOfWork.Repository<Assignment>().Add(assignment);

            // Notify all students
            var students = await _unitOfWork.Repository<Student>().GetAllAsync();
            foreach (var student in students)
            {
                var notification = new Notification
                {
                    UserId = student.UserId,
                    Title = "New Assignment",
                    Message = $"A new assignment '{assignment.Title}' has been posted. Due date: {assignment.DueDate:MMM dd, yyyy}.",
                    Type = "AssignmentDue",
                    CreatedAt = System.DateTime.UtcNow
                };
                _unitOfWork.Repository<Notification>().Add(notification);
            }

            await _unitOfWork.Complete();

            assignmentDto.Id = assignment.Id;
            return Ok(assignmentDto);
        }

        [HttpPost("{id}/submit")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> SubmitAssignment(int id, SubmissionDto submissionDto)
        {
            var userId = int.Parse(User.Claims.FirstOrDefault(c => c.Type == "userId")?.Value ?? "0");
            System.Console.WriteLine($"[ASSIGNMENTS-CONTROLLER] Student User ID: {userId} submitting for Assignment ID: {id}");
            
            // Need to find the Student entity ID for this User ID
            var students = await _unitOfWork.Repository<Student>().GetAllAsync();
            var student = students.FirstOrDefault(s => s.UserId == userId);
            
            if (student == null) {
                System.Console.WriteLine($"[ASSIGNMENTS-CONTROLLER] Error: Student not found for User ID {userId}");
                return BadRequest("Student not found");
            }

            var submission = new Submission
            {
                AssignmentId = id,
                StudentId = student.Id,
                Content = submissionDto.Content,
                SubmittedAt = System.DateTime.UtcNow
            };

            _unitOfWork.Repository<Submission>().Add(submission);
            await _unitOfWork.Complete();
            System.Console.WriteLine($"[ASSIGNMENTS-CONTROLLER] Submission saved successfully. Submission ID: {submission.Id}");

            // Notify Teacher
            var assignment = await _unitOfWork.Repository<Assignment>().GetByIdAsync(id);
            if (assignment != null)
            {
                System.Console.WriteLine($"[ASSIGNMENTS-CONTROLLER] Found Assignment: {assignment.Title}. Notifying Teacher ID: {assignment.TeacherId}");
                var teachers = await _unitOfWork.Repository<Teacher>().GetAllAsync();
                var teacher = teachers.FirstOrDefault(t => t.Id == assignment.TeacherId);
                
                if (teacher != null)
                {
                    var studentUser = await _unitOfWork.Repository<User>().GetByIdAsync(student.UserId);
                    var studentName = studentUser?.FullName ?? "A student";

                    var notification = new Notification
                    {
                        UserId = teacher.UserId,
                        Title = "New Assignment Submission",
                        Message = $"{studentName} has submitted their work for: {assignment.Title}",
                        Type = "SubmissionReceived",
                        CreatedAt = System.DateTime.UtcNow
                    };
                    _unitOfWork.Repository<Notification>().Add(notification);
                    await _unitOfWork.Complete();
                    System.Console.WriteLine($"[ASSIGNMENTS-CONTROLLER] Notification sent to Teacher (User ID: {teacher.UserId}) for Assignment: {assignment.Title}");
                }
                else
                {
                    System.Console.WriteLine($"[ASSIGNMENTS-CONTROLLER] Warning: Teacher entity not found for ID {assignment.TeacherId}");
                }
            }
            else
            {
                System.Console.WriteLine($"[ASSIGNMENTS-CONTROLLER] Warning: Assignment not found for ID {id}");
            }

            return Ok();
        }

        [HttpGet("{id}/submissions")]
        [Authorize(Roles = "Teacher")]
        public async Task<ActionResult<IEnumerable<SubmissionDto>>> GetSubmissions(int id)
        {
            var submissions = await _unitOfWork.Repository<Submission>().GetAllAsync();
            var assignmentSubmissions = submissions.Where(s => s.AssignmentId == id).ToList();

            var students = await _unitOfWork.Repository<Student>().GetAllAsync();
            var users = await _unitOfWork.Repository<User>().GetAllAsync();
            
            return Ok(assignmentSubmissions.Select(s => {
                var student = students.FirstOrDefault(st => st.Id == s.StudentId);
                var user = student != null ? users.FirstOrDefault(u => u.Id == student.UserId) : null;

                return new SubmissionDto
                {
                    Id = s.Id,
                    AssignmentId = s.AssignmentId,
                    Content = s.Content,
                    StudentName = user?.FullName ?? "Unknown Student"
                };
            }));
        }
    }
}
