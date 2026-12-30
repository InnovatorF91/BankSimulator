using ServerProject.Common;

namespace ServerProject.Tests.Common.Exceptions
{
	public class DbDeadlockExceptionTests
	{
		// UT-SV-DEADLOCKEX-001
		[Fact]
		public void Constructor_WithInnerException_PreservesBaseExceptionContract()
		{
			// Arrange
			var innerException = new InvalidOperationException("Simulated database deadlock.");
			const string message = "Database deadlock.";

			// Act
			var exception = new DbDeadlockException(message, innerException);

			// Assert
			Assert.IsAssignableFrom<UnableToOperateDBException>(exception);
			Assert.Equal("Database deadlock.", exception.Message);
			Assert.Same(innerException, exception.InnerException);
			Assert.False(exception.Result);
			Assert.Equal(-1, exception.ErrorCode);
		}
	}
}