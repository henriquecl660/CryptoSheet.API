using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Infrastructure.Migrations
{
    public abstract class DatabaseVersions
    {
        public const int TABLE_USER = 1;
        public const int TABLE_REFRESH_TOKEN = 2;
    }
}
