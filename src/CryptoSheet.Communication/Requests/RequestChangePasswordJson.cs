using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Communication.Requests
{
    public class RequestChangePasswordJson
    {
        
        public Guid UserIdentifier { get; set; } = Guid.NewGuid();
        public string Password { get; set; } = string.Empty;

        public string NewPassword { get; set; } = string.Empty;

    }
}
