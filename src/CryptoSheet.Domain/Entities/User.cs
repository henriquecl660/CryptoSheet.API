using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Domain.Entities
{
    public class User: EntityBase
    {
        public Guid UserIdentifier { get; set; } = Guid.NewGuid();

        public string Name { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public DateTime BirthDate { get; set; } = DateTime.UnixEpoch;

    }
}
