using ServerProject.Common;
using ShareProject.Common;

namespace ServerProject.Tests.Common.Exceptions
{
	public class CardOperationExceptionTests
	{
		// UT-SV-CARDEX-001
		[Fact]
		public void Constructor_CardNotFoundOrAccessDenied_PreservesErrorCodeAndMessage()
		{
			// Arrange
			var errorCode = CardErrorCode.CardNotFoundOrAccessDenied;
			const string message = "Card not found or access denied.";

			// Act
			var exception = new CardOperationException(errorCode, message);

			// Assert
			Assert.Equal(CardErrorCode.CardNotFoundOrAccessDenied, exception.ErrorCode);
			Assert.Equal("Card not found or access denied.", exception.Message);
			Assert.Null(exception.InnerException);
		}

		// UT-SV-CARDEX-002
		[Fact]
		public void Constructor_CardExpired_PreservesErrorCodeAndMessage()
		{
			// Arrange
			var errorCode = CardErrorCode.CardExpired;
			const string message = "Card expired.";

			// Act
			var exception = new CardOperationException(errorCode, message);

			// Assert
			Assert.Equal(CardErrorCode.CardExpired, exception.ErrorCode);
			Assert.Equal("Card expired.", exception.Message);
			Assert.Null(exception.InnerException);
		}
	}
}