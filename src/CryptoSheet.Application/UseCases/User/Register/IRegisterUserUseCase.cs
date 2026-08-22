using CryptoSheet.Communication.Requests;
using CryptoSheet.Communication.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Application.UseCases.User.Register
{
    public interface IRegisterUserUseCase
    {
        public Task<ResponseRegisteredUserJson> Execute(RequestRegisterUserJson request);
    }
}
