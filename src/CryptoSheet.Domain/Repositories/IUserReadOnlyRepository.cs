using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Domain.Repositories
{
    public interface IUserReadOnlyRepository
    {
        public Task<Entities.User> GetByGuid(Guid guid);

        public Task<Entities.User> GetByUserName(string name);

    }
}
