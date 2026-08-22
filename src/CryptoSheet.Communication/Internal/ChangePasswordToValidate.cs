using CryptoSheet.Communication.Requests;
using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Communication.Internal
{
    public class ChangePasswordToValidate
    {
        public RequestChangePasswordJson RequestChangePasswordJson { get; set; } = new RequestChangePasswordJson();
        public string PasswordFromRequest { get; set; } = string.Empty;

        public string PasswordFromDatabaseEncripted { get; set; } = string.Empty;
        
    }
}
