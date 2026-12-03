using ServerProject.Common;

namespace ServerProject.Tests
{
	public class UnitTest1
	{
		[Fact]
		public void Validate_ValidPassword_ReturnsSuccess()
		{
			// Arrange
			var validator = new PasswordValidator();
			string password = "Test1234";

			// Act
			var result = validator.Validate(password);

			// Assert
			Assert.True(result.IsValid);
			Assert.Equal(string.Empty, result.Message);
		}
	}
}