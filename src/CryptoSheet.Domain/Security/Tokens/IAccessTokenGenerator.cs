using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Infrastructure.Domain.Tokens
{
    public interface IAccessTokenGenerator
    {
        public string Generate(Guid userIdentifier);
    }
}
