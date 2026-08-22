using CryptoSheet.Domain.Security.Tokens;
using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Infrastructure.Security.Tokens.Access.Refresh
{
    public class RefreshTokenGenerator : IRefreshTokenGenerator
    {
        public string Generate() => Convert.ToBase64String(Guid.NewGuid().ToByteArray());
    }
}
