using ServerProject.Common;
using ShareProject.Common;

namespace ServerProject.Tests.Common.Exceptions
{
	public class AuthOperationExceptionTests
	{
		// UT-SV-AUTHEX-001
		[Fact]
		public void Constructor_LoginIdNotFound_PreservesErrorCodeAndMessage()
		{
			// Arrange
			var errorCode = AuthErrorCode.LoginIdNotFound;
			const string message = "Login ID not found.";

			// Act
			var exception = new AuthOperationException(errorCode, message);

			// Assert
			Assert.Equal(AuthErrorCode.LoginIdNotFound, exception.ErrorCode);
			Assert.Equal("Login ID not found.", exception.Message);
			Assert.Null(exception.InnerException);
		}

		// UT-SV-AUTHEX-002
		[Fact]
		public void Constructor_PasswordInvalid_PreservesErrorCodeAndMessage()
		{
			// Arrange
			var errorCode = AuthErrorCode.PasswordInvalid;
			const string message = "Password invalid.";

			// Act
			var exception = new AuthOperationException(errorCode, message);

			// Assert
			Assert.Equal(AuthErrorCode.PasswordInvalid, exception.ErrorCode);
			Assert.Equal("Password invalid.", exception.Message);
			Assert.Null(exception.InnerException);
		}
	}
}