using CleanBackend.Application.Users.Dtos;

namespace CleanBackend.Application.Users.Services;

public interface IAuthService
{
    Task<AuthResponse?> LoginAsync(LoginRequest request);
    Task<AuthResponse> RegisterAsync(CreateUserRequest request);
}