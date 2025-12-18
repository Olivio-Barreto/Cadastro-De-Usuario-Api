using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CadastroUsuario.Domain.Entities;
using CadastroUsuario.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace CadastroUsuario.Infrastructure.Token;

public class TokenService : ITokenService
{
    private readonly IConfiguration _configuration;

    public TokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(User user)
    {
        var claims = new List<Claim>()
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Name, user.Name),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.Role, user.Role.ToString()),
        };

        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"] ?? string.Empty));
        var signingCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

        var expirationTimeInMinutes = jwtSettings.GetValue<int>("ExpirationTimeInMinutes");
        var expires = DateTime.UtcNow.AddMinutes(expirationTimeInMinutes);

        string issuer = jwtSettings.GetValue<string>("Issuer") ?? throw new SecurityTokenInvalidIssuerException("Issuer not found");
        string audience = jwtSettings.GetValue<string>("Audience") ?? throw new SecurityTokenInvalidAudienceException("Audience not found");

        
        // token
        var token = new JwtSecurityToken(
            issuer: issuer, // quem emite
            audience: audience, // quem consome
            claims: claims,
            expires: expires,
            signingCredentials: signingCredentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}