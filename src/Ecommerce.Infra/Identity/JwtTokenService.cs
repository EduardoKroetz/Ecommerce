using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Ecommerce.Application.Extensions;
using Ecommerce.Application.Interfaces.Infra;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Ecommerce.Infra.Identity;

public class JwtTokenService : ITokenService
{
    private readonly SymmetricSecurityKey _key;
    private readonly string _jwtIssuer;
    private readonly string _jwtAudience;
    private readonly double _expiryInMinutes;
    private readonly TimeProvider _timeProvider;

    public JwtTokenService(IConfiguration configuration, TimeProvider timeProvider)
    {
        var jwtIssuer = configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("JWT Issuer is not configured.");
        var jwtAudience = configuration["Jwt:Audience"] ?? throw new InvalidOperationException("JWT Audience is not configured.");
        var jwtKey = configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key is not configured.");
        var expires = configuration["Jwt:ExpiryInMinutes"] ?? throw new InvalidOperationException("JWT ExpiryInMinutes is not configured.");

        _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        _jwtIssuer = jwtIssuer;
        _jwtAudience = jwtAudience;
        _expiryInMinutes = double.Parse(expires);
        _timeProvider = timeProvider;
    }

    public string GenerateAccessToken(IUser user, int customerId, int? sellerId)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email),
            new(AppClaimTypes.CustomerId, customerId.ToString()),
        };

        if (sellerId.HasValue)
            claims.Add(new Claim(AppClaimTypes.SellerId, sellerId.Value.ToString()));

        var creds = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtIssuer,
            audience: _jwtAudience,
            claims: claims,
            expires: _timeProvider.GetUtcDateTime().AddMinutes(_expiryInMinutes),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }


}
