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
    public class AnnouncementsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public AnnouncementsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AnnouncementDto>>> GetAnnouncements()
        {
            var announcements = await _unitOfWork.Repository<Announcement>().GetAllAsync();
            var teachers = await _unitOfWork.Repository<Teacher>().GetAllAsync();
            var users = await _unitOfWork.Repository<User>().GetAllAsync();

            return Ok(announcements.Select(a => {
                var teacher = teachers.FirstOrDefault(t => t.Id == a.TeacherId);
                var user = teacher != null ? users.FirstOrDefault(u => u.Id == teacher.UserId) : null;

                return new AnnouncementDto
                {
                    Id = a.Id,
                    Title = a.Title,
                    Content = a.Content,
                    CreatedAt = a.CreatedAt,
                    CreatedBy = user?.FullName ?? "Unknown Teacher"
                };
            }));
        }

        [HttpPost]
        [Authorize(Roles = "Teacher")]
        public async Task<ActionResult<AnnouncementDto>> CreateAnnouncement(AnnouncementDto announcementDto)
        {
            var userId = int.Parse(User.Claims.FirstOrDefault(c => c.Type == "userId")?.Value ?? "0");
            var teachers = await _unitOfWork.Repository<Teacher>().GetAllAsync();
            var teacher = teachers.FirstOrDefault(t => t.UserId == userId);
            
            if (teacher == null) return BadRequest("Teacher not found");

            var announcement = new Announcement
            {
                Title = announcementDto.Title,
                Content = announcementDto.Content,
                TeacherId = teacher.Id,
                CreatedAt = System.DateTime.UtcNow
            };

            _unitOfWork.Repository<Announcement>().Add(announcement);
            await _unitOfWork.Complete();

            announcementDto.Id = announcement.Id;
            announcementDto.CreatedAt = announcement.CreatedAt;
            return Ok(announcementDto);
        }
    }
}
