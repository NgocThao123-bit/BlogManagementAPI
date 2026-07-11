using BlogManagementAPI.Domain.Entities;

namespace BlogManagementAPI.Application.Interfaces
{
    public interface IJwtTokenService
    {
        string GenerateToken(User user);
    }
}
