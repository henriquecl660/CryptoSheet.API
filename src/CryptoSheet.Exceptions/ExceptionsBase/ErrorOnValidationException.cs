using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace CryptoSheet.Exceptions.ExceptionsBase
{
    public class ErrorOnValidationException : CryptoSheetException
    {
        private readonly IList<string> _errorMessages;

        public ErrorOnValidationException(IList<string> errorMessages) : base(string.Empty)
        {
            _errorMessages = errorMessages;
        }

        public override IList<string> GetErrorMessages() => _errorMessages;


        public override HttpStatusCode GetStatusCode() => HttpStatusCode.BadRequest;
    }
}
