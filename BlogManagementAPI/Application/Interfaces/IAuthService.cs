using BlogManagementAPI.Domain.DTOs.Auth;

namespace BlogManagementAPI.Application.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse> RegisterAsync(RegisterRequest request);
        Task<LoginResponse> LoginAsync(LoginRequest loginRequest);
    }
}
