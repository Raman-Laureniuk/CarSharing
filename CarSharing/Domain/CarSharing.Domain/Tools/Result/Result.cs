namespace CarSharing.Domain.Tools.Result
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class Result
    {
        public bool                              IsSuccess { get; }
        public IReadOnlyCollection<ErrorDetails> Errors    { get; }

        protected Result(bool isSuccess, IReadOnlyCollection<ErrorDetails> errors)
        {
            Validate(isSuccess, errors);

            IsSuccess = isSuccess;
            Errors    = errors;
        }

        private static void Validate(bool isSuccess, IReadOnlyCollection<ErrorDetails> errors)
        {
            if (isSuccess)
            {
                if (errors != null)
                {
                    throw new ArgumentException("Successful result must not have errors.");
                }
            }
            else
            {
                if (errors == null || errors.Count == 0)
                {
                    throw new ArgumentException("Unsuccessful result must have errors.");
                }

                if (errors.Any(x => x == null))
                {
                    throw new ArgumentException("Null errors are not allowed.");
                }
            }
        }

        public static Result Success()                                         => new Result(true,  null);
        public static Result Error  (IReadOnlyCollection<ErrorDetails> errors) => new Result(false, errors);
        public static Result Error  (ErrorDetails error)                       => Error([ error ]);

        public static implicit operator Result(List<ErrorDetails> errors)      => Error(errors);
        public static implicit operator Result(ErrorDetails error)             => Error(error);
    }
}
