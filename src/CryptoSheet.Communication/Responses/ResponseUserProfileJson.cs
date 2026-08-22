using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Communication.Responses
{
    public class ResponseUserProfileJson
    {
        public string Name { get; set; } = string.Empty;

        public DateTime BirthDate { get; set; } = DateTime.MinValue;
    }
}
