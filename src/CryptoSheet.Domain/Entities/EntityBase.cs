using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Domain.Entities
{
    public class EntityBase
    {
        public Int64 Id { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;

        public DateTime UpdatedOn { get; set; } = DateTime.UnixEpoch;

        public string UpdatedBy { get; set; } = string.Empty;
    }
}
