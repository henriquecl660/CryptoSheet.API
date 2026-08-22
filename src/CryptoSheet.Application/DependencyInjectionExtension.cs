using CryptoSheet.Application.UseCases.Login.DoLogin;
using CryptoSheet.Application.UseCases.User.ChangePassword;
using CryptoSheet.Application.UseCases.User.Delete;
using CryptoSheet.Application.UseCases.User.Profile;
using CryptoSheet.Application.UseCases.User.Register;
using CryptoSheet.Application.UseCases.User.Update;
using CryptoSheet.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Application
{
    public static class DependencyInjectionExtension
    {
        public static void AddApplication(this IServiceCollection services)
        {
           AddUseCases(services);
        }

        private static void AddUseCases(IServiceCollection services)
        {
            services.AddScoped<IRegisterUserUseCase, RegisterUserUseCase>();
            services.AddScoped<IUpdateUserUseCase, UpdateUserUseCase>();
            services.AddScoped<IGetUserProfileUseCase, GetUserProfileUseCase>();
            services.AddScoped<IRequestDeleteUseCase, RequestDeleteUseCase>();
            services.AddScoped<IChangePasswordUseCase, ChangePasswordUseCase>();
            services.AddScoped<IDoLoginUseCase, DoLoginUseCase>();
        }
    }
}
