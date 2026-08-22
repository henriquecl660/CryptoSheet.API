using CryptoSheet.Communication.Requests;
using CryptoSheet.Communication.Responses;
using CryptoSheet.Domain.Entities;
using CryptoSheet.Domain.Extensions;
using CryptoSheet.Domain.Repositories;
using CryptoSheet.Domain.Security.Cryptography;
using CryptoSheet.Domain.Security.Tokens;
using CryptoSheet.Exceptions.ExceptionsBase;
using CryptoSheet.Infrastructure.Domain.Tokens;
using System;
using System.Collections.Generic;
using System.Text;

namespace CryptoSheet.Application.UseCases.Login.DoLogin
{
    public class DoLoginUseCase : IDoLoginUseCase
    {

        private readonly ITokenRepository _tokenRepository;
        private readonly IRefreshTokenGenerator _refreshTokenGenerator;
        private readonly IAccessTokenGenerator _accessTokenGenerator;
        private readonly IUserReadOnlyRepository _userReadOnlyRepository;
        private readonly IPasswordEncripter _passworEncripter;
        private readonly IUnitOfWork _unitOfWork;

        public DoLoginUseCase
        (
            ITokenRepository tokenRepository,
            IUnitOfWork unitOfWork,
            IAccessTokenGenerator accessTokenGenerator,
            IRefreshTokenGenerator refreshTokenGenerator,
            IPasswordEncripter passwordEncripter,
            IUserReadOnlyRepository userReadOnlyRepository
        )
        {
            _tokenRepository = tokenRepository;
            _unitOfWork = unitOfWork;
            _accessTokenGenerator = accessTokenGenerator;
            _refreshTokenGenerator = refreshTokenGenerator;
            _passworEncripter = passwordEncripter;
            _userReadOnlyRepository = userReadOnlyRepository;

        }


        public async Task<ResponseRegisteredUserJson> Execute(RequestLoginJson request)
        {

            Domain.Entities.User user = await _userReadOnlyRepository.GetByUserName(request.Name);
       
            

            if(user is null || _passworEncripter.IsValid(request.Password, user.Password).IsFalse())
            {
                throw new InvalidLoginException();
            }

            var refreshToken = await CreateAndSaveRefreshToken(user);

            return new ResponseRegisteredUserJson
            {
                Name = user.Name,
                Tokens = new ResponseTokensJson
                {
                    AccessToken = _accessTokenGenerator.Generate(user.UserIdentifier),
                    RefreshToken = refreshToken
                }
            };
           
        }

        private async Task<string> CreateAndSaveRefreshToken(Domain.Entities.User user)
        {
            var refreshToken = new Domain.Entities.RefreshToken
            {
                Value = _refreshTokenGenerator.Generate(),
                UserId = user.Id
            };

            await _tokenRepository.SaveNewRefreshToken(refreshToken);

            await _unitOfWork.Commit();

            return refreshToken.Value;
        }
    }
}
