using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Domain.Security.Cryptography
{
    public interface IPasswordEncripter
    {

        public string Encrypt(string password);

        public bool IsValid(string password, string passwordHash);
    }
}
