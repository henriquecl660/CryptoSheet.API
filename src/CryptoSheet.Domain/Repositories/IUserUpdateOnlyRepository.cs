using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Domain.Repositories
{
    public interface IUserUpdateOnlyRepository
    {
        public Task<Entities.User> GetByGuid(Guid guid);

        public void Update(Entities.User user);
    }
}
