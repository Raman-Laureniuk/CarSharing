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
        private const int    DEFAULT_STATUS_CODE = StatusCodes.Status400BadRequest;
        private const string DEFAULT_TITLE       = null;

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
                Status = errors.Select(x => x.ErrorType).ToStatusCode(),
                Title  = errors.Select(x => x.ErrorType).ToTitle(),
                Detail = errors.Select(x => x.Message)  .ToDetail()
            };
        }

        private static int ToStatusCode(this IEnumerable<ErrorType> errorTypes)
        {
            ArgumentNullException.ThrowIfNull(errorTypes);
            
            ErrorType[] errors = errorTypes.Distinct().ToArray();

            return errors.Length == 1 ? errors[0].ToStatusCode() : DEFAULT_STATUS_CODE;
        }

        private static int ToStatusCode(this ErrorType errorType)
        {
            return errorType switch
            {
                ErrorType.Unknown      => StatusCodes.Status400BadRequest,
                ErrorType.Validation   => StatusCodes.Status422UnprocessableEntity,
                ErrorType.NotFound     => StatusCodes.Status404NotFound,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Conflict     => StatusCodes.Status409Conflict,

                _                      => throw new ArgumentOutOfRangeException(nameof(errorType))
            };
        }

        private static string ToTitle(this IEnumerable<ErrorType> errorTypes)
        {
            ArgumentNullException.ThrowIfNull(errorTypes);
            
            ErrorType[] errors = errorTypes.Distinct().ToArray();

            return errors.Length == 1 ? errors[0].ToTitle() : DEFAULT_TITLE;
        }

        private static string ToTitle(this ErrorType errorType)
        {
            return errorType switch
            {
                ErrorType.Unknown      => "Unknown Error",
                ErrorType.Validation   => "Validation Error",
                ErrorType.NotFound     => "Resource Not Found",
                ErrorType.Unauthorized => "Unauthorized",
                ErrorType.Conflict     => "Conflict",

                _                      => throw new ArgumentOutOfRangeException(nameof(errorType))
            };
        }

        private static string ToDetail(this IEnumerable<string> messages)
        {
            ArgumentNullException.ThrowIfNull(messages);
            
            return string.Join(Environment.NewLine, messages);
        }
    }
}
