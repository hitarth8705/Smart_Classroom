using BCrypt.Net;
using Microsoft.AspNetCore.Mvc;
using SmartClassroom.API.DTOs;
using SmartClassroom.Core.Entities;
using SmartClassroom.Core.Enums;
using SmartClassroom.Core.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SmartClassroom.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITokenService _tokenService;

        public AuthController(IUnitOfWork unitOfWork, ITokenService tokenService)
        {
            _unitOfWork = unitOfWork;
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
        {
            var users = await _unitOfWork.Repository<User>().GetAllAsync();
            var user = users.FirstOrDefault(x => x.Username == loginDto.Username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
            {
                return Unauthorized("Invalid username or password");
            }

            return new UserDto
            {
                Username = user.Username,
                FullName = user.FullName,
                Token = _tokenService.CreateToken(user),
                Role = user.Role.ToString()
            };
        }

        [HttpPost("register")]
        public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
        {
            var users = await _unitOfWork.Repository<User>().GetAllAsync();
            if (users.Any(x => x.Username == registerDto.Username))
            {
                return BadRequest("Username is taken");
            }

            var user = new User
            {
                Username = registerDto.Username,
                Email = registerDto.Email,
                FullName = registerDto.FullName,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password),
                Role = Enum.Parse<UserRole>(registerDto.Role)
            };

            _unitOfWork.Repository<User>().Add(user);
            await _unitOfWork.Complete();

            if (user.Role == UserRole.Teacher)
            {
                var teacher = new Teacher { UserId = user.Id, Subject = registerDto.Details };
                _unitOfWork.Repository<Teacher>().Add(teacher);
            }
            else
            {
                var student = new Student { UserId = user.Id, Grade = registerDto.Details };
                _unitOfWork.Repository<Student>().Add(student);
            }

            await _unitOfWork.Complete();

            return new UserDto
            {
                Username = user.Username,
                FullName = user.FullName,
                Token = _tokenService.CreateToken(user),
                Role = user.Role.ToString()
            };
        }
    }
}
