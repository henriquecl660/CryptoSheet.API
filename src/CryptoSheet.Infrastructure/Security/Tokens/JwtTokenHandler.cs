using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Infrastructure.Security.Tokens
{
    public abstract class JwtTokenHandler
    {
        protected static SymmetricSecurityKey SecurityKey (string securityKey)
        {
            var bytes = Encoding.UTF8.GetBytes(securityKey);

            return new SymmetricSecurityKey(bytes);
        }
    }
}
