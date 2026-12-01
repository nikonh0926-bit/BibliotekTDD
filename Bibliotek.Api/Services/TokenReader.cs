using Bibliotek.Api.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Http.Features;

namespace Bibliotek.Api.Services;

public class TokenReader : ITokenReader
{
    public TokenInfo? ReadToken(string authHeader)
    {
        if(string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith(
            "Bearer",
            StringComparison.OrdinalIgnoreCase
        ))
            return null;

        var token = authHeader.Replace("Bearer ", "");

        var handler = new JwtSecurityTokenHandler();
        if(!handler.CanReadToken(token))
            return null;

        var jwt = handler.ReadJwtToken(token);

        /* 
            { HEADER
            "alg": "HS256",
            "typ": "JWT"
            }

            { CLAIMS
            "sub": "dsd89-sd9s0-dsfjs",
            "name": "Hode Kode",
            "admin": true,
            "iat": 1792571298
            } 
        */
        return new TokenInfo
        {
            Header = jwt.Header.ToDictionary(
                item => item.Key,
                item => item.Value),
            
            Claims = jwt.Claims.Select( claim => new TokenInfo.TokenClaim
            {
                Type = claim.Type,
                Value = claim.Value
            }).ToList()
        };
    }

    public Guid? GetUserId(string authHeader)
    {
        var tokenInfo = ReadToken(authHeader);
        if(tokenInfo == null)
            return null;

        var userIdClaims = tokenInfo.Claims.FirstOrDefault(claim => claim.Type == "sub");

        if(userIdClaims == null || !Guid.TryParse(userIdClaims.Value, out var userId))
            return null;

        return userId;
    }

    public string CreateToken(User user, string key)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.userId.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.Username)
        };

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddDays(3),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}