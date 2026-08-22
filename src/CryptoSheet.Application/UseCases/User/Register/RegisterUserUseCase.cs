using CryptoSheet.Communication.Requests;
using CryptoSheet.Communication.Responses;
using CryptoSheet.Domain.Repositories;
using CryptoSheet.Domain.Security.Cryptography;
using CryptoSheet.Exceptions.ExceptionsBase;
using Mapster;
using System;
using System.Collections.Generic;
using System.Security.AccessControl;
using System.Text;

namespace CryptoSheet.Application.UseCases.User.Register
{
    public class RegisterUserUseCase : IRegisterUserUseCase
    {

        private readonly IPasswordEncripter _passwordEncripter;
        private readonly IUserWriteOnlyRepository _userWriteOnlyRepository;
        private readonly IUnitOfWork _unitOfWork;

        public RegisterUserUseCase(
             IPasswordEncripter passwordEncripter
            ,IUserWriteOnlyRepository userWriteOnlyRepository
            ,IUnitOfWork unitOfWork

        )

        {
            _passwordEncripter = passwordEncripter;
            _userWriteOnlyRepository = userWriteOnlyRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<ResponseRegisteredUserJson> Execute(RequestRegisterUserJson request)
        {

            await Validate(request);

            var user = request.Adapt<Domain.Entities.User>();
            user.Password = _passwordEncripter.Encrypt(request.Password);

            await _userWriteOnlyRepository.Add(user);

            await _unitOfWork.Commit();

            
           

            return new ResponseRegisteredUserJson
            {
                Name = user.Name
            };

        }

        public async Task Validate(RequestRegisterUserJson request)
        {

            var validator = new RegisterUserValidator();

            var result = await validator.ValidateAsync(request);

            if (!result.IsValid)
            {
                var errorMessages = result.Errors.Select(e => e.ErrorMessage).ToList();

                throw new ErrorOnValidationException(errorMessages);

            }
        }
    }
}
