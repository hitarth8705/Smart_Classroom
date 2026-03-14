using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClassroom.API.DTOs;
using SmartClassroom.Core.Entities;
using SmartClassroom.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SmartClassroom.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SubmissionsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public SubmissionsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet("assignment/{assignmentId}")]
        [Authorize(Roles = "Teacher")]
        public async Task<ActionResult<IEnumerable<SubmissionDto>>> GetSubmissionsByAssignment(int assignmentId)
        {
            var submissions = await _unitOfWork.Repository<Submission>().GetAllAsync();
            var students = await _unitOfWork.Repository<Student>().GetAllAsync();
            var users = await _unitOfWork.Repository<User>().GetAllAsync();

            var assignmentSubmissions = submissions.Where(s => s.AssignmentId == assignmentId);

            return Ok(assignmentSubmissions.Select(s => {
                var student = students.FirstOrDefault(st => st.Id == s.StudentId);
                var user = student != null ? users.FirstOrDefault(u => u.Id == student.UserId) : null;

                return new SubmissionDto
                {
                    Id = s.Id,
                    AssignmentId = s.AssignmentId,
                    Content = s.Content,
                    StudentName = user?.FullName ?? "Unknown Student",
                    Grade = s.Grade,
                    Status = s.Status,
                    SubmittedAt = s.SubmittedAt
                };
            }));
        }

        [HttpGet("my-submissions")]
        [Authorize(Roles = "Student")]
        public async Task<ActionResult<IEnumerable<SubmissionDto>>> GetMySubmissions()
        {
            var userId = int.Parse(User.Claims.FirstOrDefault(c => c.Type == "userId")?.Value ?? "0");
            var students = await _unitOfWork.Repository<Student>().GetAllAsync();
            var student = students.FirstOrDefault(st => st.UserId == userId);
            
            if (student == null) return BadRequest("Student not found");

            var submissions = await _unitOfWork.Repository<Submission>().GetAllAsync();
            var mySubmissions = submissions.Where(s => s.StudentId == student.Id);

            return Ok(mySubmissions.Select(s => new SubmissionDto
            {
                Id = s.Id,
                AssignmentId = s.AssignmentId,
                Content = s.Content,
                Grade = s.Grade,
                Status = s.Status,
                SubmittedAt = s.SubmittedAt
            }));
        }

        [HttpPost]
        [Authorize(Roles = "Student")]
        public async Task<ActionResult<SubmissionDto>> SubmitAssignment(SubmissionDto submissionDto)
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId")?.Value;
            if (string.IsNullOrEmpty(userIdClaim)) return BadRequest("User ID claim missing");
            var userId = int.Parse(userIdClaim);

            System.Console.WriteLine($"[SUBMIT] Student User ID: {userId} submitting for Assignment ID: {submissionDto.AssignmentId}");

            var students = await _unitOfWork.Repository<Student>().GetAllAsync();
            var student = students.FirstOrDefault(s => s.UserId == userId);

            if (student == null) {
                System.Console.WriteLine("[SUBMIT] Student entity not found");
                return BadRequest("Student not found");
            }

            var submission = new Submission
            {
                AssignmentId = submissionDto.AssignmentId,
                StudentId = student.Id,
                Content = submissionDto.Content,
                SubmittedAt = System.DateTime.UtcNow,
                Status = "Submitted"
            };

            _unitOfWork.Repository<Submission>().Add(submission);
            await _unitOfWork.Complete();
            System.Console.WriteLine($"[SUBMIT] Submission saved with ID: {submission.Id}");

            // Notify Teacher
            var assignment = await _unitOfWork.Repository<Assignment>().GetByIdAsync(submission.AssignmentId);
            if (assignment != null)
            {
                System.Console.WriteLine($"[SUBMISSIONS-CONTROLLER] Found Assignment: {assignment.Title}. Notifying Teacher ID: {assignment.TeacherId}");
                var teacher = await _unitOfWork.Repository<Teacher>().GetByIdAsync(assignment.TeacherId);
                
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
                    System.Console.WriteLine($"[SUBMISSIONS-CONTROLLER] Notification sent to Teacher (User ID: {teacher.UserId}) for Assignment: {assignment.Title}");
                }
                else {
                    System.Console.WriteLine($"[SUBMISSIONS-CONTROLLER] Warning: Teacher entity not found for ID {assignment.TeacherId}");
                }
            }
            else {
                System.Console.WriteLine($"[SUBMISSIONS-CONTROLLER] Warning: Assignment entity not found for ID {submission.AssignmentId}");
            }

            submissionDto.Id = submission.Id;
            submissionDto.Status = submission.Status;
            submissionDto.SubmittedAt = submission.SubmittedAt;
            return Ok(submissionDto);
        }

        [HttpPost("grade")]
        [Authorize(Roles = "Teacher")]
        public async Task<ActionResult> GradeSubmission(SubmissionDto gradeDto)
        {
            var submission = await _unitOfWork.Repository<Submission>().GetByIdAsync(gradeDto.Id);
            if (submission == null) return NotFound();

            submission.Grade = gradeDto.Grade;
            submission.Status = "Graded";

            _unitOfWork.Repository<Submission>().Update(submission);

            // Notify student
            var student = await _unitOfWork.Repository<Student>().GetByIdAsync(submission.StudentId);
            if (student != null)
            {
                var notification = new Notification
                {
                    UserId = student.UserId,
                    Title = "Assignment Graded",
                    Message = $"Great news! Your assignment has been graded. You received: {gradeDto.Grade}",
                    Type = "GradeUploaded",
                    CreatedAt = System.DateTime.UtcNow
                };
                _unitOfWork.Repository<Notification>().Add(notification);
            }

            await _unitOfWork.Complete();
            return Ok();
        }
    }
}
