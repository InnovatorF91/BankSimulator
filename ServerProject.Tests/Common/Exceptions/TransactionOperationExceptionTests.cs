using ServerProject.Common;
using ShareProject.Common;

namespace ServerProject.Tests.Common.Exceptions
{
	public class TransactionOperationExceptionTests
	{
		// UT-SV-TRANEX-001
		[Fact]
		public void Constructor_TransactionNotFound_PreservesErrorCodeAndMessage()
		{
			// Arrange
			var errorCode = TransactionErrorCode.TransactionNotFound;
			const string message = "Transaction not found.";

			// Act
			var exception = new TransactionOperationException(errorCode, message);

			// Assert
			Assert.Equal(TransactionErrorCode.TransactionNotFound, exception.ErrorCode);
			Assert.Equal("Transaction not found.", exception.Message);
			Assert.Null(exception.InnerException);
		}

		// UT-SV-TRANEX-002
		[Fact]
		public void Constructor_InsufficientBalance_PreservesErrorCodeAndMessage()
		{
			// Arrange
			var errorCode = TransactionErrorCode.InsufficientBalance;
			const string message = "Insufficient balance.";

			// Act
			var exception = new TransactionOperationException(errorCode, message);

			// Assert
			Assert.Equal(TransactionErrorCode.InsufficientBalance, exception.ErrorCode);
			Assert.Equal("Insufficient balance.", exception.Message);
			Assert.Null(exception.InnerException);
		}
	}
}