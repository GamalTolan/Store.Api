using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Store.Application.Commons;
using Store.Application.Commons.Interfaces;
using Store.Application.Commons.Models;
using Store.Application.Commons.Settings;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Security;
using System.Security.Claims;
using System.Text;

namespace Store.Infrastructure.Identity;

public sealed class JwtTokenGenerator(IOptions<JwtSettings> settings) : ITokenGenerator
{
    private readonly JwtSettings _settings = settings.Value;
    public AccessTokenResult GenerateToken(Guid userId, string email, string? displayName, IEnumerable<string> roles)
    {
        var expiration = DateTime.UtcNow.AddMinutes(_settings.AccesTokenExpirationMinutes);
        var claims = new List<Claim>()
        {
            new Claim(JwtRegisteredClaimNames.Sub,userId.ToString()),
            new Claim(JwtRegisteredClaimNames.Email,email),
            new Claim(JwtRegisteredClaimNames.Exp,expiration.ToString()),
            new Claim(ClaimTypes.NameIdentifier , userId.ToString()),
            new Claim(ClaimTypes.Email,email)
        };
        if (!string.IsNullOrWhiteSpace(displayName))
          claims.Add(new Claim("display_name", displayName));
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken
            (
             issuer: _settings.Issuer,
             audience: _settings.Audience,
             claims: claims,
             signingCredentials : credentials
            );

        var written = new JwtSecurityTokenHandler().WriteToken(token);

        return new AccessTokenResult(written, expiration);

    }
}
