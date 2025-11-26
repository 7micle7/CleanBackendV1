using AutoMapper;
using CleanBackend.Application.Common.Security;
using CleanBackend.Application.Interfaces;
using CleanBackend.Application.Users.Dtos;
using CleanBackend.Domain.Entities;

namespace CleanBackend.Application.Users.Services;

public class UserService(IUserRepository userRepository, IMapper mapper, IPasswordHashStrategy passwordHashStrategy) : IUserService
{
    public async Task<int> CreateUserAsync(CreateUserRequest request)
    {
        var hashedPassword = passwordHashStrategy.Hash(request.Password);
        
        var user = mapper.Map<User>(request);
        user.Password = hashedPassword;
        
        await userRepository.AddAsync(user);
        
        return user.Id;
    }

    public async Task<UserDto?> GetByIdAsync(int id)
    {
        var user = await userRepository.GetByIdAsync(id);
        
        return user is null ? null : mapper.Map<UserDto>(user);
    }

    public async Task<IReadOnlyList<UserDto>> GetAllAsync()
    {
        var users = await userRepository.GetAllAsync();
        
        return mapper.Map<IReadOnlyList<UserDto>>(users);
    }

    public async Task<bool> UpdateUserAsync(UpdateUserRequest request)
    {
        var user = await userRepository.GetByIdAsync(request.Id);
        if (user == null)
        {
            return false;
        }

        mapper.Map(request, user);

        await userRepository.UpdateAsync(user);
        
        return true;
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        var user = await userRepository.GetByIdAsync(id);
        if (user == null)
        {
            return false;
        }

        await userRepository.DeleteAsync(user);
        
        return true;
    }
}