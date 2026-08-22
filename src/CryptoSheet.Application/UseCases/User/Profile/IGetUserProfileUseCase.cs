using CryptoSheet.Communication.Requests;
using CryptoSheet.Communication.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Application.UseCases.User.Profile
{
    public interface IGetUserProfileUseCase
    {
        public Task<ResponseUserProfileJson> Execute(RequestUserProfileJson request);
    }
}
