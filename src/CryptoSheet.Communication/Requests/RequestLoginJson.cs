using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Communication.Requests
{
    public class RequestLoginJson
    {
        public string Name { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }
}
