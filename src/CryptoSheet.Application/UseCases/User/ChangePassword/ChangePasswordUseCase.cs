using CryptoSheet.Communication.Internal;
using CryptoSheet.Communication.Requests;
using CryptoSheet.Communication.Responses;
using CryptoSheet.Domain.Entities;
using CryptoSheet.Domain.Extensions;
using CryptoSheet.Domain.Repositories;
using CryptoSheet.Domain.Security.Cryptography;
using CryptoSheet.Exceptions;
using CryptoSheet.Exceptions.ExceptionsBase;
using Mapster;
using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Application.UseCases.User.ChangePassword
{
    public class ChangePasswordUseCase: IChangePasswordUseCase
    {

        private readonly IPasswordEncripter _passwordEncripter;
        private readonly IUserUpdateOnlyRepository _userUpdateOnlyRepository;
        private readonly IUserReadOnlyRepository _userReadOnlyRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ChangePasswordUseCase
        (
             IPasswordEncripter passwordEncripter
            ,IUserUpdateOnlyRepository userUpdateOnlyRepository
            ,IUnitOfWork unitOfWork 
            ,IUserReadOnlyRepository userReadOnlyRepository
        )
        {
            _passwordEncripter = passwordEncripter;
            _userUpdateOnlyRepository = userUpdateOnlyRepository;
            _unitOfWork = unitOfWork;
            _userReadOnlyRepository = userReadOnlyRepository;
        }

        public async Task Execute(RequestChangePasswordJson request)
        {

            var passwordFromRequest = request.Password;

            var user = await _userReadOnlyRepository.GetByGuid(request.UserIdentifier);

            var passwordFromDatabaseEncripted = user.Password;

            ChangePasswordToValidate data = new ();
            data.RequestChangePasswordJson = request;
            data.PasswordFromRequest = passwordFromRequest;
            data.PasswordFromDatabaseEncripted = passwordFromDatabaseEncripted;

            Validate(data);

            user.Password = _passwordEncripter.Encrypt(data.RequestChangePasswordJson.NewPassword);

            _userUpdateOnlyRepository.Update(user);

            await _unitOfWork.Commit();
        }

        private void Validate(ChangePasswordToValidate data)
        {
            var result = new ChangePasswordValidator().Validate(data);

            if (_passwordEncripter.IsValid(data.PasswordFromRequest, data.PasswordFromDatabaseEncripted).IsFalse())
                result.Errors.Add(new FluentValidation.Results.ValidationFailure(string.Empty, ResourceMessagesException.PASSWORD_DIFFERENT_CURRENT_PASSWORD));

            if (result.IsValid.IsFalse())
                throw new ErrorOnValidationException(result.Errors.Select(e => e.ErrorMessage).ToList());
        }
    }
}
