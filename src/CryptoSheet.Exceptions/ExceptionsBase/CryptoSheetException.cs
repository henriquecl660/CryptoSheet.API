using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace CryptoSheet.Exceptions.ExceptionsBase
{
    public abstract class CryptoSheetException : SystemException
    {
        protected CryptoSheetException(string message) : base(message) { }

        public abstract IList<string> GetErrorMessages();
        public abstract HttpStatusCode GetStatusCode();
    }
}
