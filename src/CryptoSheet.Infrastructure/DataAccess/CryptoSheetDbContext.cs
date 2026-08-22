using CryptoSheet.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Infrastructure.DataAccess
{
    public class CryptoSheetDbContext : DbContext
    {
        public CryptoSheetDbContext(DbContextOptions options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CryptoSheetDbContext).Assembly);
        }
        
            
        
    }
}
