using CryptoSheet.Communication.Requests;
using CryptoSheet.Domain.Extensions;
using CryptoSheet.Exceptions;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Application.UseCases.User.Update
{
    public class UpdateUserValidator: AbstractValidator<RequestUpdateUserJson>
    {
        public UpdateUserValidator()
        {
            RuleFor(request => request.Name).NotEmpty().WithMessage(ResourceMessagesException.NAME_EMPTY);
        }
    }
}
