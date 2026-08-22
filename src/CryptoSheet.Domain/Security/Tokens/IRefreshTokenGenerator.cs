using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Domain.Security.Tokens
{
    public interface IRefreshTokenGenerator
    {
        public string Generate();
    }
}
