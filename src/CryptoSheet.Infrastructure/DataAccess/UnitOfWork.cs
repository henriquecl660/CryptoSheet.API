using CryptoSheet.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Infrastructure.DataAccess
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly CryptoSheetDbContext _dbContext;
        public UnitOfWork(CryptoSheetDbContext dbContext)
        {
            _dbContext = dbContext; 
        }
        public async Task Commit()
        {
            await _dbContext.SaveChangesAsync();
        }

    }
}
