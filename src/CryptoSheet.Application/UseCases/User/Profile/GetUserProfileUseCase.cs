using CryptoSheet.Application.UseCases.User.Register;
using CryptoSheet.Communication.Requests;
using CryptoSheet.Communication.Responses;
using CryptoSheet.Domain.Repositories;
using CryptoSheet.Exceptions.ExceptionsBase;
using Mapster;
using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Application.UseCases.User.Profile
{

    public class GetUserProfileUseCase : IGetUserProfileUseCase
    {
        private readonly IUserReadOnlyRepository _userReadOnlyRepository;

        public GetUserProfileUseCase(IUserReadOnlyRepository userReadOnlyRepository)
        {
            _userReadOnlyRepository = userReadOnlyRepository;
        }
        public async Task<ResponseUserProfileJson> Execute(RequestUserProfileJson request)
        {

            var response = await _userReadOnlyRepository.GetByGuid(request.UserIdentifier);

            return response.Adapt<ResponseUserProfileJson>();
        }

    }
}
