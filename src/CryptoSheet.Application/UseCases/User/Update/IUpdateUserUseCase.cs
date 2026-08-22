using CryptoSheet.Communication.Requests;
using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Application.UseCases.User.Update
{
    public interface IUpdateUserUseCase
    {
        public Task Execute(RequestUpdateUserJson request);
    }
}
