using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Restaurant.Application.Auth;

namespace Restaurant.Infrastructure.Identity;

public class JwtTokenGenerator
{
    private readonly JwtSettings _settings;
    private readonly TimeProvider _timeProvider;

    public JwtTokenGenerator(JwtSettings settings, TimeProvider timeProvider)
    {
        _settings = settings;
        _timeProvider = timeProvider;
    }

    public AuthResponse Generate(IdentityUser user, IEnumerable<string> roles)
    {
        // Sadržaj tokena je čitljiv svakome, pa u njega ne ide ništa tajno.
        var claims = new List<Claim> { new("sub", user.Id) };
        claims.AddRange(roles.Select(role => new Claim("role", role)));

        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var expiresAt = now.AddMinutes(_settings.ExpiresMinutes);
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = _settings.Issuer,
            Audience = _settings.Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = expiresAt,
            // Potpis: ko nema ključ, ne može da napravi ni izmeni token.
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        return new AuthResponse(new JsonWebTokenHandler().CreateToken(descriptor), expiresAt);
    }
}
