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
            Assert.Throws<ArgumentException>(() => new ResultTestClass(true, []                                                          ));
            Assert.Throws<ArgumentException>(() => new ResultTestClass(true, [ new ErrorDetails(ErrorType.Validation, "TestValidation") ]));
        }

        [TestMethod]
        public void Constructor_IsSuccessTrue_ErrorCollectionNull_ResultCreated()
        {
            Result result = new ResultTestClass(true, null);

            Assert.IsNotNull(result);
            Assert.IsTrue   (result.IsSuccess);
            Assert.IsNull   (result.Errors);
        }

        #endregion Success

        #region Error

        [TestMethod]
        public void Constructor_IsSuccessFalse_ErrorCollectionNull_ArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new ResultTestClass(false, null));
        }

        [TestMethod]
        public void Constructor_IsSuccessFalse_ErrorCollectionEmpty_ArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new ResultTestClass(false, []));
        }

        [TestMethod]
        public void Constructor_IsSuccessFalse_ErrorCollectionHasNullValues_ArgumentException()
        {
            ErrorDetails error1 = new ErrorDetails(ErrorType.Validation, "Test1");
            ErrorDetails error2 = new ErrorDetails(ErrorType.Validation, "Test2");

            Assert.Throws<ArgumentException>(() => new ResultTestClass(false, [ null                   ]));
            Assert.Throws<ArgumentException>(() => new ResultTestClass(false, [ null,   error1         ]));
            Assert.Throws<ArgumentException>(() => new ResultTestClass(false, [ error1, null           ]));
            Assert.Throws<ArgumentException>(() => new ResultTestClass(false, [ error1, null  , error2 ]));
        }

        [TestMethod]
        public void Constructor_IsSuccessFalse_ErrorCollectionHasSingleValue_ResultCreated()
        {
            IReadOnlyCollection<ErrorDetails> errors = [ new ErrorDetails(ErrorType.Validation, "TestValidation") ];

            Result result = new ResultTestClass(false, errors);

            Assert.IsNotNull(result);
            Assert.IsFalse  (result.IsSuccess);
            Assert.IsNotNull(result.Errors);
            Assert.AreEqual (1,                    result.Errors.Count);
            Assert.AreEqual (ErrorType.Validation, result.Errors.Single().ErrorType);
            Assert.AreEqual ("TestValidation",     result.Errors.Single().Message);
        }

        [TestMethod]
        public void Constructor_IsSuccessFalse_ErrorCollectionHasMultipleValues_ResultCreated()
        {
            IReadOnlyCollection<ErrorDetails> errors = [ new ErrorDetails(ErrorType.Validation, "TestValidation"), new ErrorDetails(ErrorType.Conflict, "TestConflict") ];
            
            Result result = new ResultTestClass(false, errors);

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

        #region Single Error Param

        [TestMethod]
        public void Static_Error_NullError_ArgmentException()
        {
            Assert.Throws<ArgumentException>(() => Result.Error((ErrorDetails)null));
        }

        [TestMethod]
        public void Static_Error_ErrorHasValue_ResultCreated()
        {
            Result result = Result.Error(new ErrorDetails(ErrorType.Validation, "TestValidation"));

            Assert.IsNotNull(result);
            Assert.IsFalse  (result.IsSuccess);
            Assert.IsNotNull(result.Errors);
            Assert.AreEqual (1,                    result.Errors.Count);
            Assert.AreEqual (ErrorType.Validation, result.Errors.Single().ErrorType);
            Assert.AreEqual ("TestValidation",     result.Errors.Single().Message);
        }

        #endregion Single Error Param

        #region Errors Collection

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
        public void Static_Error_ErrorCollectionHasSingleValue_ResultCreated()
        {
            IReadOnlyCollection<ErrorDetails> errors = [ new ErrorDetails(ErrorType.Validation, "TestValidation") ];

            Result result = Result.Error(errors);

            Assert.IsNotNull(result);
            Assert.IsFalse  (result.IsSuccess);
            Assert.IsNotNull(result.Errors);
            Assert.AreEqual (1,                    result.Errors.Count);
            Assert.AreEqual (ErrorType.Validation, result.Errors.Single().ErrorType);
            Assert.AreEqual ("TestValidation",     result.Errors.Single().Message);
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

        #endregion Errors Collection

        #endregion Error

        #endregion Static Creation

        #region Implicit Creation

        #region Error

        #region Single Error Param
        
        [TestMethod]
        public void Implicit_Error_NullErrorDetails_ArgumentException()
        {
            Assert.Throws<ArgumentException>(() => { Result result = (ErrorDetails)null; });
        }

        [TestMethod]
        public void Implicit_Error_ErrorHasValue_ResultCreated()
        {
            Result result = new ErrorDetails(ErrorType.Validation, "TestValidation");

            Assert.IsNotNull(result);
            Assert.IsFalse  (result.IsSuccess);
            Assert.IsNotNull(result.Errors);
            Assert.AreEqual (1,                    result.Errors.Count);
            Assert.AreEqual (ErrorType.Validation, result.Errors.Single().ErrorType);
            Assert.AreEqual ("TestValidation",     result.Errors.Single().Message);
        }

        #endregion Single Error Param

        #region Errors List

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
        public void Implicit_Error_ErrorListHasSingleValue_ResultCreated()
        {
            List<ErrorDetails> errors = [ new ErrorDetails(ErrorType.Validation, "TestValidation") ];

            Result result = errors;

            Assert.IsNotNull(result);
            Assert.IsFalse  (result.IsSuccess);
            Assert.IsNotNull(result.Errors);
            Assert.AreEqual (1,                    result.Errors.Count);
            Assert.AreEqual (ErrorType.Validation, result.Errors.Single().ErrorType);
            Assert.AreEqual ("TestValidation",     result.Errors.Single().Message);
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

        #endregion Errors List

        #endregion Error

        #endregion Implicit Creation
    }
}
