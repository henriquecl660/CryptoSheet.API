using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Domain.Repositories
{
    public interface IUserDeleteOnlyRespository
    {
        Task DeleteAccount(Guid userIdentifier);
    }
}
