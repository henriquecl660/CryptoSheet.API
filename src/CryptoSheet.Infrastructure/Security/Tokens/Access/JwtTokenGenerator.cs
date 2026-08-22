using CryptoSheet.Infrastructure.Domain.Tokens;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CryptoSheet.Infrastructure.Security.Tokens.Access
{
    public class JwtTokenGenerator : JwtTokenHandler, IAccessTokenGenerator
    {

        private readonly uint _expirationTimeMinutes;
        private readonly string _signingKey;
        private readonly IConfiguration _config;

        public JwtTokenGenerator(uint expirationTimeMinutes, string signingKey, IConfiguration config)
        {
            _expirationTimeMinutes = expirationTimeMinutes;
            _signingKey = signingKey;
            _config = config;
        }

        public string Generate(Guid userIdentifier)
        {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]!);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Sid, userIdentifier.ToString()),
                new Claim(ClaimTypes.Role, "Admin") // Optional: add user roles
            }),
            Expires = DateTime.UtcNow.AddHours(1),
            Issuer = _config["Jwt:Issuer"],
            Audience = _config["Jwt:Audience"],
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);

        }
    }
}
