using ServerProject.Common;

namespace ServerProject.Tests.Common.Exceptions
{
	public class CardNumberConflictExceptionTests
	{
		// UT-SV-CARDNUMEX-001
		[Fact]
		public void Constructor_WithInnerException_PreservesMessageAndInnerException()
		{
			// Arrange
			var innerException = new InvalidOperationException("Duplicate card number.");
			const string message = "Card number conflict.";

			// Act
			var exception = new CardNumberConflictException(message, innerException);

			// Assert
			Assert.Equal("Card number conflict.", exception.Message);
			Assert.Same(innerException, exception.InnerException);
		}
	}
}