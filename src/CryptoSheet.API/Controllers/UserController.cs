using CryptoSheet.Application.UseCases.User.ChangePassword;
using CryptoSheet.Application.UseCases.User.Delete;
using CryptoSheet.Application.UseCases.User.Profile;
using CryptoSheet.Application.UseCases.User.Register;
using CryptoSheet.Application.UseCases.User.Update;
using CryptoSheet.Communication.Requests;
using CryptoSheet.Communication.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CryptoSheet.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        [HttpPost]
        [ProducesResponseType(typeof(ResponseRegisteredUserJson), StatusCodes.Status201Created)]
        public async Task<IActionResult> Register
        (
             [FromServices] IRegisterUserUseCase useCase
            ,[FromBody] RequestRegisterUserJson request
        )
        {
            var result = await useCase.Execute(request);

            return Created(string.Empty, result);
        }

        [HttpGet]
        [ProducesResponseType(typeof(ResponseUserProfileJson), StatusCodes.Status200OK)]
        [Authorize]

        public async Task<IActionResult> GetUserProfile
        (
            [FromServices] IGetUserProfileUseCase useCase,
            [FromQuery] RequestUserProfileJson request
        )
        {

            var result = await useCase.Execute(request);
            return Ok(result);
        }


        [HttpPut]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
        
        public async Task<IActionResult> Update
        (
           [FromServices] IUpdateUserUseCase useCase,
           [FromBody] RequestUpdateUserJson request
        )
        {
            await useCase.Execute(request);

            return NoContent();
        }

        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Delete
        (
            [FromServices] IRequestDeleteUseCase useCase,
            [FromQuery] RequestDeleteUserJson request
        )
        {
            await useCase.Execute(request);

            return NoContent();
            
        }

        [HttpPut("change-password")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
        
        public async Task<IActionResult> ChangePassword
        (
            [FromServices] IChangePasswordUseCase useCase,
            [FromBody] RequestChangePasswordJson request  
        )
        {
            await useCase.Execute(request);

            return NoContent();
        }

    }
}
