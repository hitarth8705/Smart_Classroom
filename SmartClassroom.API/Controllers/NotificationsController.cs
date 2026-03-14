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
    public class NotificationsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public NotificationsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<NotificationDto>>> GetMyNotifications()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId")?.Value;
            var userId = int.Parse(userIdClaim ?? "0");
            var notifications = await _unitOfWork.Repository<Notification>().GetAllAsync();

            return Ok(notifications.Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new NotificationDto
                {
                    Id = n.Id,
                    Title = n.Title,
                    Message = n.Message,
                    IsRead = n.IsRead,
                    Type = n.Type,
                    CreatedAt = n.CreatedAt
                }));
        }

        [HttpPost("mark-read/{id}")]
        public async Task<ActionResult> MarkAsRead(int id)
        {
            var notification = await _unitOfWork.Repository<Notification>().GetByIdAsync(id);
            if (notification == null) return NotFound();

            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId")?.Value;
            var userId = int.Parse(userIdClaim ?? "0");
            if (notification.UserId != userId) return Forbid();

            notification.IsRead = true;
            _unitOfWork.Repository<Notification>().Update(notification);
            await _unitOfWork.Complete();

            return Ok();
        }

        [HttpPost("send-alert")]
        [Authorize(Roles = "Teacher")]
        public async Task<ActionResult> SendAlert(NotificationDto alertDto)
        {
            // For now, send to all students (simplified)
            var students = await _unitOfWork.Repository<Student>().GetAllAsync();
            foreach (var student in students)
            {
                var notification = new Notification
                {
                    UserId = student.UserId,
                    Title = alertDto.Title,
                    Message = alertDto.Message,
                    Type = "ManualAlert",
                    CreatedAt = System.DateTime.UtcNow
                };
                _unitOfWork.Repository<Notification>().Add(notification);
            }

            await _unitOfWork.Complete();
            return Ok();
        }
    }
}
