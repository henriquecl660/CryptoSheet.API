using CryptoSheet.Application.SharedValidators;
using CryptoSheet.Communication.Internal;
using CryptoSheet.Communication.Requests;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Application.UseCases.User.ChangePassword
{
    public class ChangePasswordValidator : AbstractValidator<ChangePasswordToValidate>
    {
        public ChangePasswordValidator()
        {
            RuleFor(x => x.RequestChangePasswordJson.NewPassword).SetValidator(new PasswordValidator<ChangePasswordToValidate>());
        }
    }
}
