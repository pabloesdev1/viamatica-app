// JwtTokenService.cs
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using ViamaticaApp.Api.Application.Interfaces;
using ViamaticaApp.Api.Domain.Entities;

namespace ViamaticaApp.Api.Infrastructure.Security;

public class JwtTokenService : ITokenService
{
    private readonly IConfiguration _cfg;
    private readonly IEncryptionService _enc;

    public JwtTokenService(IConfiguration cfg, IEncryptionService enc)
    {
        _cfg = cfg;
        _enc = enc;
    }

    public (string Token, DateTime ExpiresAt) CreateToken(User user, string roleName)
    {
        var expires = DateTime.UtcNow.AddMinutes(int.Parse(_cfg["Security:JwtMinutes"] ?? "60"));

        // Claims con el valor cifrado
        var claims = new[]
        {
            new Claim("uid", _enc.Encrypt(user.Id.ToString())),
            new Claim("usr", _enc.Encrypt(user.Username)),
            new Claim("rol", _enc.Encrypt(roleName))
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_cfg["Security:JwtKey"]!));
        var jwt = new JwtSecurityToken(
            issuer: _cfg["Security:JwtIssuer"],
            claims: claims,
            expires: expires,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return (new JwtSecurityTokenHandler().WriteToken(jwt), expires);
    }
}