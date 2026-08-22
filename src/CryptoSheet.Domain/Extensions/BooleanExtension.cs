using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Domain.Extensions
{
    public static class BooleanExtension
    {
        public static bool IsFalse(this bool value) => !value;
    }
}
