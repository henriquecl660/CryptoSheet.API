using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Communication.Responses
{
    public class ResponseRegisteredUserJson
    {
        public string Name { get; set; } = string.Empty;

        public ResponseTokensJson Tokens { get; set; } = default!;
    }
}
