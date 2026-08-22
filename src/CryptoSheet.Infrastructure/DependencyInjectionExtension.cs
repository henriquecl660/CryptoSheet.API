using CryptoSheet.Domain.Security.Cryptography;
using CryptoSheet.Infrastructure.DataAccess;
using CryptoSheet.Infrastructure.Extensions;
using CryptoSheet.Infrastructure.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using FluentMigrator;
using FluentMigrator.Runner;
using System.Reflection;
using CryptoSheet.Domain.Repositories;
using CryptoSheet.Infrastructure.DataAccess.Repositories;
using CryptoSheet.Infrastructure.Domain.Tokens;
using Microsoft.Extensions.Configuration;
using CryptoSheet.Infrastructure.Security.Tokens.Access;
using CryptoSheet.Domain.Security.Tokens;
using CryptoSheet.Infrastructure.Security.Tokens.Access.Refresh;

namespace CryptoSheet.Infrastructure
{
    public static class DependencyInjectionExtension
    {
        public static void AddInsfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            AddRepositories(services);
            AddPasswordEncripter(services);
            AddDbContext_SqlServer(services, configuration);
            AddFluentMigrator_SqlServer(services, configuration);
            AddTokens(services, configuration);

        }

        private static void AddRepositories(IServiceCollection services)
        {
            services.AddScoped<IUserWriteOnlyRepository, UserRepository>();
            services.AddScoped<IUserUpdateOnlyRepository, UserRepository>();
            services.AddScoped<IUserReadOnlyRepository, UserRepository>();
            services.AddScoped<IUserDeleteOnlyRespository, UserRepository>();
            services.AddScoped<ITokenRepository, TokenRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
        }

        private static void AddPasswordEncripter(IServiceCollection services)
        {
            services.AddScoped<IPasswordEncripter, BCryptNet>();
        }

        private static void AddDbContext_SqlServer(IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.ConnectionString();
            services.AddDbContext<CryptoSheetDbContext>(dbContextOptions =>
                {
                    dbContextOptions.UseSqlServer(connectionString);
                }
            );
        }

        private static void AddFluentMigrator_SqlServer(IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.ConnectionString();

            services.AddFluentMigratorCore().ConfigureRunner(options =>
            {
                options
                .AddSqlServer()
                .WithGlobalConnectionString(connectionString)
                .ScanIn(Assembly.Load("CryptoSheet.Infrastructure")).For.All();
                
            });
        }

        private static void AddTokens(IServiceCollection services, IConfiguration configuration)
        {
            var expirationTimeMinutes = configuration.GetValue<uint>("Settings:Jwt:ExpirationTimeMinutes");
            var signingKey = configuration.GetValue<string>("Settings:Jwt:SigningKey");

            services.AddScoped<IAccessTokenGenerator>(option => new JwtTokenGenerator(expirationTimeMinutes, signingKey!, configuration));
            services.AddScoped<IRefreshTokenGenerator, RefreshTokenGenerator>();

        }


    }
};
