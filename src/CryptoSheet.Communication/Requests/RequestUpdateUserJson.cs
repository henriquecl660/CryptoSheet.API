using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Communication.Requests
{
    public class RequestUpdateUserJson
    {

        public Guid UserIdentifier { get; set; }
        
        public string Name { get; set; } = string.Empty;

    }
}
