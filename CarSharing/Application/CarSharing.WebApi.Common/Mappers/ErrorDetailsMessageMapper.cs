namespace CarSharing.WebApi.Common.Mappers
{
    using System;
    using CarSharing.Domain.Tools.Result;
    using CarSharing.WebApi.Common.Message;

    internal static class ErrorDetailsMessageMapper
    {
        public static ErrorDetailsMessage ToErrorDetailsMessage(this ErrorDetails errorDetails)
        {
            if (errorDetails == null)
            {
                return null;
            }

            return new ErrorDetailsMessage()
            {
                ErrorType = errorDetails.ErrorType.ToErrorType(),
                Message   = errorDetails.Message
            };
        }

        private static string ToErrorType(this ErrorType errorType)
        {
            return errorType switch
            {
                ErrorType.Unknown      => "unknown",
                ErrorType.Validation   => "validation",
                ErrorType.NotFound     => "not_found",
                ErrorType.Unauthorized => "unauthorized",
                ErrorType.Conflict     => "conflict",

                _                      => throw new ArgumentOutOfRangeException(nameof(errorType))
            };
        }
    }
}
