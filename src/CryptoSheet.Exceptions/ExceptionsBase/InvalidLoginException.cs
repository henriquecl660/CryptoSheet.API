using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace CryptoSheet.Exceptions.ExceptionsBase
{
    public class InvalidLoginException : CryptoSheetException
    {
        public InvalidLoginException(): base(ResourceMessagesException.NAME_OR_PASSWORD_INVALID) 
        {
        }

        public override IList<string> GetErrorMessages() => [Message];

        public override HttpStatusCode GetStatusCode() => HttpStatusCode.Unauthorized;

    }
}

