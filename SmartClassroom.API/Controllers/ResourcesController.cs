using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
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
    public class ResourcesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _environment;

        public ResourcesController(IUnitOfWork unitOfWork, IWebHostEnvironment environment)
        {
            _unitOfWork = unitOfWork;
            _environment = environment;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ResourceDto>>> GetResources()
        {
            var resources = await _unitOfWork.Repository<Resource>().GetAllAsync();
            var teachers = await _unitOfWork.Repository<Teacher>().GetAllAsync();
            var users = await _unitOfWork.Repository<User>().GetAllAsync();

            return Ok(resources.Select(r => {
                var teacher = teachers.FirstOrDefault(t => t.Id == r.TeacherId);
                var user = teacher != null ? users.FirstOrDefault(u => u.Id == teacher.UserId) : null;

                return new ResourceDto
                {
                    Id = r.Id,
                    Title = r.Title,
                    Description = r.Description,
                    Url = r.Url,
                    Type = r.Type,
                    Subject = r.Subject,
                    CreatedAt = r.CreatedAt,
                    CreatedBy = user?.FullName ?? "Unknown Teacher"
                };
            }));
        }

        [HttpPost]
        [Authorize(Roles = "Teacher")]
        public async Task<ActionResult<ResourceDto>> CreateResource(ResourceDto resourceDto)
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId")?.Value;
            if (string.IsNullOrEmpty(userIdClaim)) return BadRequest("User ID claim missing from token");

            var userId = int.Parse(userIdClaim);
            var teachers = await _unitOfWork.Repository<Teacher>().GetAllAsync();
            var teacher = teachers.FirstOrDefault(t => t.UserId == userId);
            
            if (teacher == null) return BadRequest($"Teacher not found for User ID {userId}");

            var resource = new Resource
            {
                Title = resourceDto.Title,
                Description = resourceDto.Description,
                Url = resourceDto.Url,
                Type = resourceDto.Type,
                Subject = resourceDto.Subject,
                TeacherId = teacher.Id,
                CreatedAt = System.DateTime.UtcNow
            };

            _unitOfWork.Repository<Resource>().Add(resource);
            await _unitOfWork.Complete();

            resourceDto.Id = resource.Id;
            resourceDto.CreatedAt = resource.CreatedAt;
            return Ok(resourceDto);
        }

        [HttpPost("upload")]
        [Authorize(Roles = "Teacher,Student")]
        public async Task<ActionResult> UploadFile(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0) return BadRequest("No file uploaded");

                var rootPath = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
                var uploadsFolder = Path.Combine(rootPath, "uploads");
                
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = System.Guid.NewGuid().ToString() + "_" + file.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                var fileUrl = $"/uploads/{uniqueFileName}";
                return Ok(new { url = fileUrl });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Teacher")]
        public async Task<ActionResult> DeleteResource(int id)
        {
            var resource = await _unitOfWork.Repository<Resource>().GetByIdAsync(id);
            if (resource == null) return NotFound();

            _unitOfWork.Repository<Resource>().Delete(resource);
            await _unitOfWork.Complete();

            return Ok();
        }
    }
}
