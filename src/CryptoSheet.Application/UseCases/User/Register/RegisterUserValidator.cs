using CryptoSheet.Application.SharedValidators;
using CryptoSheet.Communication.Requests;
using CryptoSheet.Exceptions;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Application.UseCases.User.Register
{
    public class RegisterUserValidator : AbstractValidator<RequestRegisterUserJson>
    {
       public RegisterUserValidator()
       {
            RuleFor(user => user.Name).NotEmpty().WithMessage(ResourceMessagesException.NAME_EMPTY);
            RuleFor(user => user.Password).SetValidator(new PasswordValidator<RequestRegisterUserJson>());
            RuleFor(user => user.BirthDate).NotEqual(DateTime.MinValue).WithName(ResourceMessagesException.BIRTHDATE_EMPTY_MIN_VALUE);
       }
    }
}
