using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;

namespace CleanBackend.Application.Common.Security;

public class JwtBuilder
{
    private string? _issuer;
    private string? _audience;
    private IEnumerable<Claim>? _claims;
    private SigningCredentials? _credentials;
    private DateTime _expires;

    public JwtBuilder WithIssuer(string issuer)
    {
        _issuer = issuer;
        return this;
    }

    public JwtBuilder WithAudience(string audience)
    {
        _audience = audience;
        return this;
    }

    public JwtBuilder WithClaims(IEnumerable<Claim> claims)
    {
        _claims = claims;
        return this;
    }

    public JwtBuilder WithSigning(SigningCredentials creds)
    {
        _credentials = creds;
        return this;
    }

    public JwtBuilder ExpiresInHours(int hours)
    {
        _expires = DateTime.UtcNow.AddHours(hours);
        return this;
    }

    public JwtSecurityToken Build()
    {
        return new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: _claims,
            expires: _expires,
            signingCredentials: _credentials
        );
    }
}