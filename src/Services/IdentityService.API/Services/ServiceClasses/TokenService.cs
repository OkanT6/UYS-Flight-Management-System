using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.IdentityModel.Tokens;
using IdentityService.API.Data.Models.Entities;
using IdentityService.API.Services.Interfaces;

namespace IdentityService.API.Services.ServiceClasses;

public class TokenService : ITokenService
{
    private readonly IConfiguration _configuration;
    private readonly IDistributedCache? _cache;

    public TokenService(IConfiguration configuration, IDistributedCache? cache = null)
    {
        _configuration = configuration;
        _cache = cache;
    }

    public string GenerateAccessToken(AppUser user, IEnumerable<string> roles)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            //new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.MobilePhone, user.PhoneNumber), // 🆕 Telefon claim'i
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var expirationMinutes = Convert.ToDouble(
            _configuration["Jwt:AccessTokenExpirationMinutes"] ?? "60");

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        var randomBytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        return Convert.ToBase64String(randomBytes);
    }

    public async Task<bool> ValidateRefreshToken(Guid userId, string refreshToken)
    {
        if (_cache == null) return false;
        var storedToken = await _cache.GetStringAsync($"refresh_token:{userId}");
        return storedToken == refreshToken;
    }

    public async Task SaveRefreshToken(Guid userId, string refreshToken)
    {
        if (_cache == null) return;
        var expirationDays = Convert.ToInt32(_configuration["Jwt:RefreshTokenExpirationDays"] ?? "7");
        await _cache.SetStringAsync(
            $"refresh_token:{userId}",
            refreshToken,
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(expirationDays)
            });
    }

    public async Task RevokeRefreshToken(Guid userId)
    {
        if (_cache == null) return;
        await _cache.RemoveAsync($"refresh_token:{userId}");
    }
}