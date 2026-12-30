using ServerProject.Common;
using ShareProject.Common;

namespace ServerProject.Tests.Common.Exceptions
{
	public class AccountOperationExceptionTests
	{
		// UT-SV-ACCTEX-001
		[Fact]
		public void Constructor_AccountNotFound_PreservesErrorCodeAndMessage()
		{
			// Arrange
			var errorCode = AccountErrorCode.AccountNotFound;
			const string message = "Account not found.";

			// Act
			var exception = new AccountOperationException(errorCode, message);

			// Assert
			Assert.Equal(AccountErrorCode.AccountNotFound, exception.ErrorCode);
			Assert.Equal("Account not found.", exception.Message);
			Assert.Null(exception.InnerException);
		}

		// UT-SV-ACCTEX-002
		[Fact]
		public void Constructor_AccountAccessDenied_PreservesErrorCodeAndMessage()
		{
			// Arrange
			var errorCode = AccountErrorCode.AccountAccessDenied;
			const string message = "Account access denied.";

			// Act
			var exception = new AccountOperationException(errorCode, message);

			// Assert
			Assert.Equal(AccountErrorCode.AccountAccessDenied, exception.ErrorCode);
			Assert.Equal("Account access denied.", exception.Message);
			Assert.Null(exception.InnerException);
		}
	}
}