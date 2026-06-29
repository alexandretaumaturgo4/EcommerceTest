using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Ecommerce.Application.Common.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Ecommerce.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly JwtSettings _jwtSettings;
    private readonly AuthUserSettings _authUser;

    public IdentityService(IOptions<JwtSettings> jwtSettings, IOptions<AuthUserSettings> authUser)
    {
        _jwtSettings = jwtSettings.Value;
        _authUser = authUser.Value;
    }

    public Task<string?> AuthenticateAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        var hasValidCredentials =
            string.Equals(username, _authUser.Username, StringComparison.Ordinal) &&
            string.Equals(password, _authUser.Password, StringComparison.Ordinal);

        if (!hasValidCredentials)
            return Task.FromResult<string?>(null);

        return Task.FromResult<string?>(GenerateToken());
    }

    private string GenerateToken()
    {
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
        var signingCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, _authUser.Username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Name, _authUser.Username),
            new Claim(ClaimTypes.Role, _authUser.Role),
        };

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
            signingCredentials: signingCredentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
