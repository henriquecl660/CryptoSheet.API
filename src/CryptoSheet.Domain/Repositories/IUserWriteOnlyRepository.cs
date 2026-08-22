using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Domain.Repositories
{
    public interface IUserWriteOnlyRepository
    {
        public Task Add(Entities.User user);
    }
}
