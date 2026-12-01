namespace CarSharing.Domain.UnitTests.Tools.Result
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using CarSharing.Domain.Tools.Result;
    using CarSharing.Domain.UnitTests.Tools.Result.TestClasses;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class ResultTests
    {
        #region Constructor

        #region Success

        [TestMethod]
        public void Constructor_IsSuccessTrue_ErrorCollectionHasValue_ArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new ResultTest(true, []                                                ));
            Assert.Throws<ArgumentException>(() => new ResultTest(true, [ new ErrorDetails(ErrorType.Validation, "Test") ]));
        }

        [TestMethod]
        public void Constructor_IsSuccessTrue_ErrorCollectionNull_ResultCreated()
        {
            Result result = new ResultTest(true, null);

            Assert.IsNotNull(result);
            Assert.IsTrue   (result.IsSuccess);
            Assert.IsNull   (result.Errors);
        }

        #endregion Success

        #region Error

        [TestMethod]
        public void Constructor_IsSuccessFalse_ErrorCollectionNull_ArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new ResultTest(false, null));
        }

        [TestMethod]
        public void Constructor_IsSuccessFalse_ErrorCollectionEmpty_ArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new ResultTest(false, []));
        }

        [TestMethod]
        public void Constructor_IsSuccessFalse_ErrorCollectionHasNullValues_ArgumentException()
        {
            ErrorDetails error1 = new ErrorDetails(ErrorType.Validation, "Test1");
            ErrorDetails error2 = new ErrorDetails(ErrorType.Validation, "Test2");

            Assert.Throws<ArgumentException>(() => new ResultTest(false, [ null                   ]));
            Assert.Throws<ArgumentException>(() => new ResultTest(false, [ null,   error1         ]));
            Assert.Throws<ArgumentException>(() => new ResultTest(false, [ error1, null           ]));
            Assert.Throws<ArgumentException>(() => new ResultTest(false, [ error1, null  , error2 ]));
        }

        [TestMethod]
        public void Constructor_IsSuccessFalse_ErrorCollectionHasOneValue_ResultCreated()
        {
            IReadOnlyCollection<ErrorDetails> errors = [ new ErrorDetails(ErrorType.Validation, "Test") ];

            Result result = new ResultTest(false, errors);

            Assert.IsNotNull(result);
            Assert.IsFalse  (result.IsSuccess);
            Assert.IsNotNull(result.Errors);
            Assert.AreEqual (1,                    result.Errors.Count);
            Assert.AreEqual (ErrorType.Validation, result.Errors.Single().ErrorType);
            Assert.AreEqual ("Test",               result.Errors.Single().Message);
        }

        [TestMethod]
        public void Constructor_IsSuccessFalse_ErrorCollectionHasMultipleValues_ResultCreated()
        {
            IReadOnlyCollection<ErrorDetails> errors = [ new ErrorDetails(ErrorType.Validation, "TestValidation"), new ErrorDetails(ErrorType.Conflict, "TestConflict") ];
            
            Result result = new ResultTest(false, errors);

            Assert.IsNotNull(result);
            Assert.IsFalse  (result.IsSuccess);
            Assert.IsNotNull(result.Errors);
            Assert.AreEqual (2,                    result.Errors.Count);
            Assert.AreEqual (ErrorType.Validation, result.Errors.ElementAt(0).ErrorType);
            Assert.AreEqual (ErrorType.Conflict,   result.Errors.ElementAt(1).ErrorType);
            Assert.AreEqual ("TestValidation",     result.Errors.ElementAt(0).Message);
            Assert.AreEqual ("TestConflict",       result.Errors.ElementAt(1).Message);
        }

        #endregion Error

        #endregion Constructor
        
        #region Static Creation

        #region Success

        [TestMethod]
        public void Static_Success_ResultCreated()
        {
            Result result = Result.Success();

            Assert.IsNotNull(result);
            Assert.IsTrue   (result.IsSuccess);
            Assert.IsNull   (result.Errors);
        }

        #endregion Success

        #region Error

        #region Single ErrorDetails Param

        [TestMethod]
        public void Static_Error_NullErrorDetails_ArgmentException()
        {
            Assert.Throws<ArgumentException>(() => Result.Error((ErrorDetails)null));
        }

        [TestMethod]
        public void Static_Error_ErrorDetails_ResultCreated()
        {
            Result result = Result.Error(new ErrorDetails(ErrorType.Validation, "Test"));

            Assert.IsNotNull(result);
            Assert.IsFalse  (result.IsSuccess);
            Assert.IsNotNull(result.Errors);
            Assert.AreEqual (1,                    result.Errors.Count);
            Assert.AreEqual (ErrorType.Validation, result.Errors.Single().ErrorType);
            Assert.AreEqual ("Test",               result.Errors.Single().Message);
        }

        #endregion Single ErrorDetails Param

        #region ErrorDetails Collecction

        [TestMethod]
        public void Static_Error_NullErrorCollection_ArgumentException()
        {
            Assert.Throws<ArgumentException>(() => Result.Error((IReadOnlyCollection<ErrorDetails>)null));
        }

        [TestMethod]
        public void Static_Error_EmptyErrorCollection_ArgumentException()
        {
            Assert.Throws<ArgumentException>(() => Result.Error([]));
        }

        [TestMethod]
        public void Static_Error_ErrorCollectionHasNullValues_ArgumentException()
        {
            ErrorDetails error1 = new ErrorDetails(ErrorType.Validation, "Test1");
            ErrorDetails error2 = new ErrorDetails(ErrorType.Validation, "Test2");

            Assert.Throws<ArgumentException>(() => Result.Error([ null                   ]));
            Assert.Throws<ArgumentException>(() => Result.Error([ null,   error1         ]));
            Assert.Throws<ArgumentException>(() => Result.Error([ error1, null           ]));
            Assert.Throws<ArgumentException>(() => Result.Error([ error1, null  , error2 ]));
        }

        [TestMethod]
        public void Static_Error_ErrorCollectionHasOneValue_ResultCreated()
        {
            IReadOnlyCollection<ErrorDetails> errors = [ new ErrorDetails(ErrorType.Validation, "TestValidation") ];

            Result result = Result.Error(errors);

            Assert.IsNotNull(result);
            Assert.IsFalse  (result.IsSuccess);
            Assert.IsNotNull(result.Errors);
            Assert.AreEqual (1,                    result.Errors.Count);
            Assert.AreEqual (ErrorType.Validation, result.Errors.ElementAt(0).ErrorType);
            Assert.AreEqual ("TestValidation",     result.Errors.ElementAt(0).Message);
        }

        [TestMethod]
        public void Static_Error_ErrorCollectionHasMultipleValues_ResultCreated()
        {
            IReadOnlyCollection<ErrorDetails> errors = [ new ErrorDetails(ErrorType.Validation, "TestValidation"), new ErrorDetails(ErrorType.Conflict, "TestConflict") ];

            Result result = Result.Error(errors);

            Assert.IsNotNull(result);
            Assert.IsFalse  (result.IsSuccess);
            Assert.IsNotNull(result.Errors);
            Assert.AreEqual (2,                    result.Errors.Count);
            Assert.AreEqual (ErrorType.Validation, result.Errors.ElementAt(0).ErrorType);
            Assert.AreEqual (ErrorType.Conflict,   result.Errors.ElementAt(1).ErrorType);
            Assert.AreEqual ("TestValidation",     result.Errors.ElementAt(0).Message);
            Assert.AreEqual ("TestConflict",       result.Errors.ElementAt(1).Message);
        }

        #endregion ErrorDetails Collection

        #endregion Error

        #endregion Static Creation

        #region Implicit Creation

        #region Error

        #region Single ErrorDetails Param
        
        [TestMethod]
        public void Implicit_Error_NullErrorDetails_ArgumentException()
        {
            Assert.Throws<ArgumentException>(() => { Result result = (ErrorDetails)null; });
        }

        [TestMethod]
        public void Implicit_Error_ErrorDetails_ResultCreated()
        {
            Result result = new ErrorDetails(ErrorType.Validation, "Test");

            Assert.IsNotNull(result);
            Assert.IsFalse  (result.IsSuccess);
            Assert.IsNotNull(result.Errors);
            Assert.AreEqual (1,                    result.Errors.Count);
            Assert.AreEqual (ErrorType.Validation, result.Errors.Single().ErrorType);
            Assert.AreEqual ("Test",               result.Errors.Single().Message);
        }

        #endregion Single ErrorDetails Param

        #region ErrorDetails List

        [TestMethod]
        public void Implicit_Error_NullErrorList_ArgumentException()
        {
            Assert.Throws<ArgumentException>(() => { Result result = (List<ErrorDetails>)null; });
        }

        [TestMethod]
        public void Implicit_Error_EmptyErrorList_ArgumentException()
        {
            Assert.Throws<ArgumentException>(() => { Result result = new List<ErrorDetails>(0); });
        }

        [TestMethod]
        public void Implicit_Error_ErrorListHasNullValues_ArgumentException()
        {
            ErrorDetails error1 = new ErrorDetails(ErrorType.Validation, "Test1");
            ErrorDetails error2 = new ErrorDetails(ErrorType.Validation, "Test2");

            Assert.Throws<ArgumentException>(() => { Result result = new List<ErrorDetails>(1) { null                   }; });
            Assert.Throws<ArgumentException>(() => { Result result = new List<ErrorDetails>(2) { null,   error1         }; });
            Assert.Throws<ArgumentException>(() => { Result result = new List<ErrorDetails>(2) { error1, null           }; });
            Assert.Throws<ArgumentException>(() => { Result result = new List<ErrorDetails>(3) { error1, null  , error2 }; });
        }

        [TestMethod]
        public void Implicit_Error_ErrorListHasOneValue_ResultCreated()
        {
            List<ErrorDetails> errors = [ new ErrorDetails(ErrorType.Validation, "TestValidation") ];

            Result result = errors;

            Assert.IsNotNull(result);
            Assert.IsFalse  (result.IsSuccess);
            Assert.IsNotNull(result.Errors);
            Assert.AreEqual (1,                    result.Errors.Count);
            Assert.AreEqual (ErrorType.Validation, result.Errors.ElementAt(0).ErrorType);
            Assert.AreEqual ("TestValidation",     result.Errors.ElementAt(0).Message);
        }

        [TestMethod]
        public void Implicit_Error_ErrorListHasMultipleValues_ResultCreated()
        {
            List<ErrorDetails> errors = [ new ErrorDetails(ErrorType.Validation, "TestValidation"), new ErrorDetails(ErrorType.Conflict, "TestConflict") ];

            Result result = errors;

            Assert.IsNotNull(result);
            Assert.IsFalse  (result.IsSuccess);
            Assert.IsNotNull(result.Errors);
            Assert.AreEqual (2,                    result.Errors.Count);
            Assert.AreEqual (ErrorType.Validation, result.Errors.ElementAt(0).ErrorType);
            Assert.AreEqual (ErrorType.Conflict,   result.Errors.ElementAt(1).ErrorType);
            Assert.AreEqual ("TestValidation",     result.Errors.ElementAt(0).Message);
            Assert.AreEqual ("TestConflict",       result.Errors.ElementAt(1).Message);
        }

        #endregion ErrorDetails List

        #endregion Error

        #endregion Implicit Creation
    }
}
