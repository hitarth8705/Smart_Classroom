using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
    public class StudentsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public StudentsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetStudents()
        {
            var students = await _unitOfWork.Repository<Student>().GetAllAsync();
            var users = await _unitOfWork.Repository<User>().GetAllAsync();

            var result = students.Select(s => new
            {
                s.Id,
                FullName = users.FirstOrDefault(u => u.Id == s.UserId)?.FullName,
                s.Grade
            });

            return Ok(result);
        }
    }
}
