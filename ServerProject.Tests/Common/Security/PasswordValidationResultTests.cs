using ServerProject.Common;

namespace ServerProject.Tests.Common.Security
{
	public class PasswordValidationResultTests
	{
		// UT-SV-PVR-001
		[Fact]
		public void Success_NoArguments_ReturnsValidResult()
		{
			// Arrange: No input is required.

			// Act
			var result = PasswordValidationResult.Success();

			// Assert
			Assert.NotNull(result);
			Assert.True(result.IsValid);
			Assert.Equal(string.Empty, result.Message);
		}

		// UT-SV-PVR-002
		[Fact]
		public void Fail_WithMessage_ReturnsInvalidResult()
		{
			// Arrange
			const string message = "Password must contain at least one digit.";

			// Act
			var result = PasswordValidationResult.Fail(message);

			// Assert
			Assert.NotNull(result);
			Assert.False(result.IsValid);
			Assert.Equal(message, result.Message);
		}
	}
}
