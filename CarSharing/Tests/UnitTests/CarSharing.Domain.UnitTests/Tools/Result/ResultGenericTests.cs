namespace CarSharing.Domain.UnitTests.Tools.Result
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using CarSharing.Domain.Tools.Result;
    using CarSharing.Domain.UnitTests.Tools.Result.TestClasses;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class ResultGenericTests
    {
        #region Static Creation

        #region Success

        [TestMethod]
        public void Static_Success_ResultCreated()
        {
            Result<int> result = Result<int>.Success(1);

            Assert.IsNotNull(result);
            Assert.IsTrue   (result.IsSuccess);
            Assert.IsNull   (result.Errors);
            Assert.AreEqual (1, result.Value);
        }

        #endregion Success

        #region Error

        #region Single Error Param

        [TestMethod]
        public void Static_Error_NullError_ArgmentException()
        {
            Assert.Throws<ArgumentException>(() => Result<int>.Error((ErrorDetails)null));
        }

        [TestMethod]
        public void Static_Error_ErrorHasValue_ResultCreated()
        {
            Result<int> result = Result<int>.Error(new ErrorDetails(ErrorType.Validation, "TestValidation"));

            Assert.IsNotNull(result);
            Assert.IsFalse  (result.IsSuccess);
            Assert.IsNotNull(result.Errors);
            Assert.AreEqual (1,                    result.Errors.Count);
            Assert.AreEqual (ErrorType.Validation, result.Errors.Single().ErrorType);
            Assert.AreEqual ("TestValidation",     result.Errors.Single().Message);

            Assert.Throws<InvalidOperationException>(() => result.Value);
        }

        #endregion Single Error Param

        #region Errors Collection

        [TestMethod]
        public void Static_Error_NullErrorCollection_ArgumentException()
        {
            Assert.Throws<ArgumentException>(() => Result<int>.Error((IReadOnlyCollection<ErrorDetails>)null));
        }

        [TestMethod]
        public void Static_Error_EmptyErrorCollection_ArgumentException()
        {
            Assert.Throws<ArgumentException>(() => Result<int>.Error([]));
        }

        [TestMethod]
        public void Static_Error_ErrorCollectionHasNullValues_ArgumentException()
        {
            ErrorDetails error1 = new ErrorDetails(ErrorType.Validation, "Test1");
            ErrorDetails error2 = new ErrorDetails(ErrorType.Validation, "Test2");

            Assert.Throws<ArgumentException>(() => Result<int>.Error([ null                   ]));
            Assert.Throws<ArgumentException>(() => Result<int>.Error([ null,   error1         ]));
            Assert.Throws<ArgumentException>(() => Result<int>.Error([ error1, null           ]));
            Assert.Throws<ArgumentException>(() => Result<int>.Error([ error1, null  , error2 ]));
        }

        [TestMethod]
        public void Static_Error_ErrorCollectionHasSingleValue_ResultCreated()
        {
            IReadOnlyCollection<ErrorDetails> errors = [ new ErrorDetails(ErrorType.Validation, "TestValidation") ];

            Result<int> result = Result<int>.Error(errors);

            Assert.IsNotNull(result);
            Assert.IsFalse  (result.IsSuccess);
            Assert.IsNotNull(result.Errors);
            Assert.AreEqual (1,                    result.Errors.Count);
            Assert.AreEqual (ErrorType.Validation, result.Errors.Single().ErrorType);
            Assert.AreEqual ("TestValidation",     result.Errors.Single().Message);

            Assert.Throws<InvalidOperationException>(() => result.Value);
        }

        [TestMethod]
        public void Static_Error_ErrorCollectionHasMultipleValues_ResultCreated()
        {
            IReadOnlyCollection<ErrorDetails> errors = [ new ErrorDetails(ErrorType.Validation, "TestValidation"), new ErrorDetails(ErrorType.Conflict, "TestConflict") ];

            Result<int> result = Result<int>.Error(errors);

            Assert.IsNotNull(result);
            Assert.IsFalse  (result.IsSuccess);
            Assert.IsNotNull(result.Errors);
            Assert.AreEqual (2,                    result.Errors.Count);
            Assert.AreEqual (ErrorType.Validation, result.Errors.ElementAt(0).ErrorType);
            Assert.AreEqual (ErrorType.Conflict,   result.Errors.ElementAt(1).ErrorType);
            Assert.AreEqual ("TestValidation",     result.Errors.ElementAt(0).Message);
            Assert.AreEqual ("TestConflict",       result.Errors.ElementAt(1).Message);

            Assert.Throws<InvalidOperationException>(() => result.Value);
        }

        #endregion Errors Collection

        #endregion Error

        #endregion Static Creation

        #region Implicit Creation

        #region Success

        [TestMethod]
        public void Implicit_Success_NullValue_ResultCreated()
        {
            Result<object> result = (object)null;

            Assert.IsNotNull(result);
            Assert.IsTrue   (result.IsSuccess);
            Assert.IsNull   (result.Errors);
            Assert.IsNull   (result.Value);
        }

        [TestMethod]
        public void Implicit_Success_HasValue_ResultCreated()
        {
            Result<int> result = 1;

            Assert.IsNotNull(result);
            Assert.IsTrue   (result.IsSuccess);
            Assert.IsNull   (result.Errors);
            Assert.AreEqual (1, result.Value);
        }

        [TestMethod]
        public void Implicit_Success_HasComplexValue_ResultCreated()
        {
            Result<SomeClass> result = new SomeClass() { I = 1, S = "Test" };

            Assert.IsNotNull(result);
            Assert.IsTrue   (result.IsSuccess);
            Assert.IsNull   (result.Errors);
            Assert.IsNotNull(result.Value);
            Assert.AreEqual (1,      result.Value.I);
            Assert.AreEqual ("Test", result.Value.S);
        }

        #endregion Success

        #region Error

        #region Single Error Param

        [TestMethod]
        public void Implicit_Error_NullErrorDetails_ArgumentException()
        {
            Assert.Throws<ArgumentException>(() => { Result<int> result = (ErrorDetails)null; });
        }

        [TestMethod]
        public void Implicit_Error_ErrorHasValue_ResultCreated()
        {
            Result<int> result = new ErrorDetails(ErrorType.Validation, "TestValidation");

            Assert.IsNotNull(result);
            Assert.IsFalse  (result.IsSuccess);
            Assert.IsNotNull(result.Errors);
            Assert.AreEqual (1,                    result.Errors.Count);
            Assert.AreEqual (ErrorType.Validation, result.Errors.Single().ErrorType);
            Assert.AreEqual ("TestValidation",     result.Errors.Single().Message);

            Assert.Throws<InvalidOperationException>(() => result.Value);
        }

        #endregion Single Error Param

        #region Errors List

        [TestMethod]
        public void Implicit_Error_NullErrorList_ArgumentException()
        {
            Assert.Throws<ArgumentException>(() => { Result<int> result = (List<ErrorDetails>)null; });
        }

        [TestMethod]
        public void Implicit_Error_EmptyErrorList_ArgumentException()
        {
            Assert.Throws<ArgumentException>(() => { Result<int> result = new List<ErrorDetails>(0); });
        }

        [TestMethod]
        public void Implicit_Error_ErrorListHasNullValues_ArgumentException()
        {
            ErrorDetails error1 = new ErrorDetails(ErrorType.Validation, "Test1");
            ErrorDetails error2 = new ErrorDetails(ErrorType.Validation, "Test2");

            Assert.Throws<ArgumentException>(() => { Result<int> result = new List<ErrorDetails>(1) { null                   }; });
            Assert.Throws<ArgumentException>(() => { Result<int> result = new List<ErrorDetails>(2) { null,   error1         }; });
            Assert.Throws<ArgumentException>(() => { Result<int> result = new List<ErrorDetails>(2) { error1, null           }; });
            Assert.Throws<ArgumentException>(() => { Result<int> result = new List<ErrorDetails>(3) { error1, null  , error2 }; });
        }

        [TestMethod]
        public void Implicit_Error_ErrorListHasSingleValue_ResultCreated()
        {
            List<ErrorDetails> errors = [ new ErrorDetails(ErrorType.Validation, "TestValidation") ];

            Result<int> result = errors;

            Assert.IsNotNull(result);
            Assert.IsFalse  (result.IsSuccess);
            Assert.IsNotNull(result.Errors);
            Assert.AreEqual (1,                    result.Errors.Count);
            Assert.AreEqual (ErrorType.Validation, result.Errors.Single().ErrorType);
            Assert.AreEqual ("TestValidation",     result.Errors.Single().Message);

            Assert.Throws<InvalidOperationException>(() => result.Value);
        }

        [TestMethod]
        public void Implicit_Error_ErrorListHasMultipleValues_ResultCreated()
        {
            List<ErrorDetails> errors = [ new ErrorDetails(ErrorType.Validation, "TestValidation"), new ErrorDetails(ErrorType.Conflict, "TestConflict") ];

            Result<int> result = errors;

            Assert.IsNotNull(result);
            Assert.IsFalse  (result.IsSuccess);
            Assert.IsNotNull(result.Errors);
            Assert.AreEqual (2,                    result.Errors.Count);
            Assert.AreEqual (ErrorType.Validation, result.Errors.ElementAt(0).ErrorType);
            Assert.AreEqual (ErrorType.Conflict,   result.Errors.ElementAt(1).ErrorType);
            Assert.AreEqual ("TestValidation",     result.Errors.ElementAt(0).Message);
            Assert.AreEqual ("TestConflict",       result.Errors.ElementAt(1).Message);

            Assert.Throws<InvalidOperationException>(() => result.Value);
        }

        #endregion Errors List

        #endregion Error

        #endregion Implicit Creation
    }
}
