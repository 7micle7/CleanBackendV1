using AutoMapper;
using CleanBackend.Application.Common.Security;
using CleanBackend.Application.Interfaces;
using CleanBackend.Application.Users.Dtos;
using CleanBackend.Domain.Entities;

namespace CleanBackend.Application.Users.Services;

public class AuthService(IUserRepository users, IPasswordHashStrategy hashStrategy, IJwtTokenGenerator tokenGenerator, IMapper mapper) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(CreateUserRequest request)
    {
        var user = mapper.Map<User>(request);
        user.Password = hashStrategy.Hash(request.Password);
        user.CreatedAt = DateTime.UtcNow;

        await users.AddAsync(user);

        var token = tokenGenerator.GenerateToken(user);

        return new AuthResponse
        {
            UserId = user.Id,
            Token = token
        };
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        var user = await users.GetByEmailAsync(request.Email);
        if (user == null)
        {
            return null;
        }

        if (!hashStrategy.Verify(user.Password, request.Password))
        {
            return null;
        }

        var token = tokenGenerator.GenerateToken(user);

        return new AuthResponse
        {
            UserId = user.Id,
            Token = token
        };
    }
}