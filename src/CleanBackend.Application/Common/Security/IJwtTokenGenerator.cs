using CleanBackend.Domain.Entities;

namespace CleanBackend.Application.Common.Security;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}