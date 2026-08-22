using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Communication.Requests
{
    public class RequestUserProfileJson
    {
        public Guid UserIdentifier { get; set; } = Guid.Empty;
    }
}
