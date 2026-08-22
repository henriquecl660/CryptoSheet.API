using CryptoSheet.Communication.Requests;
using CryptoSheet.Domain.Extensions;
using CryptoSheet.Domain.Repositories;
using CryptoSheet.Exceptions.ExceptionsBase;
using Mapster;
using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Application.UseCases.User.Update
{
    public class UpdateUserUseCase : IUpdateUserUseCase
    {
        private readonly IUserUpdateOnlyRepository _userUpdateOnlyRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateUserUseCase(
            IUserUpdateOnlyRepository userUpdateOnlyRepository,
            IUnitOfWork unitOfWork
        )
        {
            _userUpdateOnlyRepository = userUpdateOnlyRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task Execute(RequestUpdateUserJson request)
        {

            await Validate(request);

            var user = await _userUpdateOnlyRepository.GetByGuid(request.UserIdentifier);


            user.UpdatedBy = "System";
            user.UpdatedOn = DateTime.Now;
            user.Name = request.Name;

            _userUpdateOnlyRepository.Update(user);

            await _unitOfWork.Commit();   

        }

        private async Task Validate(RequestUpdateUserJson request)
        {
            var validator = new UpdateUserValidator();

            var result = await validator.ValidateAsync(request);

            if (result.IsValid.IsFalse())
            {
                var errorMessages = result.Errors.Select(error => error.ErrorMessage).ToList();

                throw new ErrorOnValidationException(errorMessages);
            }
        
        }
    }
}
