using ServerProject.Common;

namespace ServerProject.Tests.Common.Exceptions
{
	public class UnableToOperateDBExceptionTests
	{
		// UT-SV-DBEX-001
		[Fact]
		public void Constructor_MessageOnly_PreservesMessageAndDefaults()
		{
			// Arrange
			const string message = "Database operation failed.";

			// Act
			var exception = new UnableToOperateDBException(message);

			// Assert
			Assert.IsAssignableFrom<InvalidOperationException>(exception);
			Assert.Equal("Database operation failed.", exception.Message);
			Assert.Null(exception.InnerException);
			Assert.False(exception.Result);
			Assert.Equal(-1, exception.ErrorCode);
		}

		// UT-SV-DBEX-002
		[Fact]
		public void Constructor_WithInnerException_PreservesMessageInnerExceptionAndDefaults()
		{
			// Arrange
			var innerException = new InvalidOperationException("Simulated connection failure.");
			const string message = "Database connection failed.";

			// Act
			var exception = new UnableToOperateDBException(message, innerException);

			// Assert
			Assert.Equal("Database connection failed.", exception.Message);
			Assert.Same(innerException, exception.InnerException);
			Assert.False(exception.Result);
			Assert.Equal(-1, exception.ErrorCode);
		}
	}
}