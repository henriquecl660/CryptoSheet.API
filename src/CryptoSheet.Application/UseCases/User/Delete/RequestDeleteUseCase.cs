using CryptoSheet.Communication.Requests;
using CryptoSheet.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Application.UseCases.User.Delete
{
    public class RequestDeleteUseCase : IRequestDeleteUseCase
    {
        private readonly IUserDeleteOnlyRespository _userDeleteOnlyRespository;
        private readonly IUnitOfWork _unitOfWork; 


        public RequestDeleteUseCase
        (
            IUserDeleteOnlyRespository userDeleteOnlyRespository
           ,IUnitOfWork unitOfWork
        )
        {
            _userDeleteOnlyRespository = userDeleteOnlyRespository;
            _unitOfWork = unitOfWork;
        }

        public async Task Execute(RequestDeleteUserJson request)
        {
            await _userDeleteOnlyRespository.DeleteAccount(request.UserIdentifier);


            await _unitOfWork.Commit();
        }

    }
}
