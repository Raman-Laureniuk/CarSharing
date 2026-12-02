namespace CarSharing.Domain.UnitTests.Tools.Result.TestClasses
{
    using System.Collections.Generic;
    using CarSharing.Domain.Tools.Result;

    internal class ResultTestClass : Result
    {
        public ResultTestClass(bool isSuccess, IReadOnlyCollection<ErrorDetails> errors)
            : base(isSuccess, errors)
        {
        }
    }
}
