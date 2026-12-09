namespace CarSharing.WebApi.Common.Mappers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using CarSharing.Domain.Tools.Result;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;

    public static class ActionResultMapper
    {
        public static IActionResult ToActionResult(this Result result)
        {
            ArgumentNullException.ThrowIfNull(result);

            return result.IsSuccess ? new OkResult()
                                    : CreateObjectResult(result.Errors);
        }
        
        public static ActionResult<TResponseMessage> ToActionResult<T, TResponseMessage>(this Result<T> result, Func<T, TResponseMessage> mapperFunc)
        {
            ArgumentNullException.ThrowIfNull(result);
            ArgumentNullException.ThrowIfNull(mapperFunc);

            return result.IsSuccess ? new OkObjectResult(mapperFunc(result.Value))
                                    : CreateObjectResult(result.Errors);
        }

        private static ObjectResult CreateObjectResult(IEnumerable<ErrorDetails> errors)
        {
            ProblemDetails problemDetails = CreateProblemDetails(errors);

            return new ObjectResult(problemDetails)
            {
                StatusCode = problemDetails.Status
            };
        }
        
        private static ProblemDetails CreateProblemDetails(IEnumerable<ErrorDetails> errors)
        {
            ArgumentNullException.ThrowIfNull(errors);

            return new ProblemDetails()
            {
                Status     = StatusCodes.Status422UnprocessableEntity,
                Title      = "Request Validation Error",
                Detail     = "One or multiple errors occurred.",
                Extensions = {
                                 [ "errors" ] = errors.Select(x => x.ToErrorDetailsMessage()).ToArray()
                             }
            };
        }
    }
}
