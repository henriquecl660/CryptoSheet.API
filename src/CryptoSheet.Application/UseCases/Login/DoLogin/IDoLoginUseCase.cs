using CryptoSheet.Communication.Requests;
using CryptoSheet.Communication.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Application.UseCases.Login.DoLogin
{
    public interface IDoLoginUseCase
    {
        public Task<ResponseRegisteredUserJson> Execute(RequestLoginJson request);
    }
}
