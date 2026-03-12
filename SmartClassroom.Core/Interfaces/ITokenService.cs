using SmartClassroom.Core.Entities;

namespace SmartClassroom.Core.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(User user);
    }
}
