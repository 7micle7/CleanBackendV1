using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CleanBackend.Application.Common.Security;
using CleanBackend.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace CleanBackend.Infrastructure.Security;

public class JwtTokenGenerator(IConfiguration config) : IJwtTokenGenerator
{
    public string GenerateToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim("name", $"{user.Name} {user.Surname}")
        };

        var token = new JwtBuilder()
            .WithIssuer(config["Jwt:Issuer"]!)
            .WithAudience(config["Jwt:Audience"]!)
            .WithClaims(claims)
            .WithSigning(creds)
            .ExpiresInHours(2)
            .Build();

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}