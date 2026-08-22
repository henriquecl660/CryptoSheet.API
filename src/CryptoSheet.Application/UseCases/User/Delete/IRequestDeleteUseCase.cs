using CryptoSheet.Communication.Requests;
using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Application.UseCases.User.Delete
{
    public interface IRequestDeleteUseCase
    {
        public Task Execute(RequestDeleteUserJson request);
    }
}
