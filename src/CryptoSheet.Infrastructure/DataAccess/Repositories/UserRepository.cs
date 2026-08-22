using CryptoSheet.Domain.Entities;
using CryptoSheet.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Infrastructure.DataAccess.Repositories
{
    public class UserRepository : IUserWriteOnlyRepository, IUserUpdateOnlyRepository, IUserReadOnlyRepository, IUserDeleteOnlyRespository
    {
        private readonly CryptoSheetDbContext _dbContext;

        public UserRepository(CryptoSheetDbContext dbContext) => _dbContext = dbContext;
        
        public async Task Add(User user) => await _dbContext.Users.AddAsync(user);

        public async Task<User> GetByGuid(Guid userIdentifier)  
        {
            return await  _dbContext
                         .Users
                         .FirstAsync(user => user.UserIdentifier == userIdentifier);
        }

        public async Task<User> GetByUserName(string name)
        {
 
            var user = await _dbContext
                         .Users
                         .FirstOrDefaultAsync(user => user.Name == name);

            if (user is null)
            {
                return null;
            }

            return user;
        }

        public void Update(User user) => _dbContext.Users.Update(user);

        public async Task DeleteAccount(Guid userIdentifier)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(user => user.UserIdentifier == userIdentifier);

            if (user is null) 
            {
                return;
            }
            

            // Remover registro de transações do usuario (quando forem criadas)
            
            //

            _dbContext.Users.Remove(user);
        }


    }
}
