using CryptoSheet.Communication.Responses;
using CryptoSheet.Exceptions;
using CryptoSheet.Exceptions.ExceptionsBase;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CryptoSheet.API.Filters
{
    public class ExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            if (context.Exception is CryptoSheetException cryptoSheetException)
                HandleProjectException(cryptoSheetException, context);
            else
                ThrownUnknownException(context);
        }

        private static void HandleProjectException(CryptoSheetException cryptoSheetException, ExceptionContext context)
        {
            context.HttpContext.Response.StatusCode = (int)cryptoSheetException.GetStatusCode();
            context.Result = new ObjectResult(new ResponseErrorJson(cryptoSheetException.GetErrorMessages()));
        }

        private static void ThrownUnknownException( ExceptionContext context)
        {
            context.HttpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Result = new ObjectResult(new ResponseErrorJson(ResourceMessagesException.UNKNOWN_ERROR));
        }
    }
}
