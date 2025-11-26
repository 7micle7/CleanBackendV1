using CleanBackend.Application.Users.Dtos;

namespace CleanBackend.Application.Users.Services;

public interface IUserService
{
    Task<UserDto?> GetByIdAsync(int id);
    Task<IReadOnlyList<UserDto>> GetAllAsync();
    Task<int> CreateUserAsync(CreateUserRequest request);
    Task<bool> UpdateUserAsync(UpdateUserRequest request);
    Task<bool> DeleteUserAsync(int id);
}