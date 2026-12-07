namespace CarSharing.Domain.Tools.Result
{
    using System;
    using System.Collections.Generic;

    public class Result<T> : Result
    {
        private readonly T _value;
        
        public T Value => IsSuccess ? _value : throw new InvalidOperationException("Returning a value from an erroneous result is not allowed.");

        protected Result(bool isSuccess, IReadOnlyCollection<ErrorDetails> errorDetails, T value) : base(isSuccess, errorDetails)
        {
            _value = value;
        }

        public static     Result<T> Success(T value)                                  => new Result<T>(true,  null,   value);
        public static new Result<T> Error  (IReadOnlyCollection<ErrorDetails> errors) => new Result<T>(false, errors, default);
        public static new Result<T> Error  (ErrorDetails error)                       => Error([ error ]);

        public static implicit operator Result<T>(T value)                            => Success(value);
        public static implicit operator Result<T>(List<ErrorDetails> errors)          => Error  (errors);
        public static implicit operator Result<T>(ErrorDetails error)                 => Error  (error);
    }
}
