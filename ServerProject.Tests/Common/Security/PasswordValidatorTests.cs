using ServerProject.Common;

namespace ServerProject.Tests.Common.Security
{
	public class PasswordValidatorTests
	{
		// UT-SV-PWD-001
		[Fact]
		public void Validate_ValidPassword_ReturnsSuccess()
		{
			// Arrange
			var validator = new PasswordValidator();
			string password = "Test1234";

			// Act
			var result = validator.Validate(password);

			// Assert
			Assert.NotNull(result);
			Assert.True(result.IsValid);
			Assert.Equal(string.Empty, result.Message);
		}

		// UT-SV-PWD-002
		[Fact]
		public void Validate_LowercaseLettersAndDigit_ReturnsSuccess()
		{
			// Arrange
			var validator = new PasswordValidator();
			string password = "abcdefg1";

			// Act
			var result = validator.Validate(password);

			// Assert
			Assert.NotNull(result);
			Assert.True(result.IsValid);
			Assert.Equal(string.Empty, result.Message);
		}

		// UT-SV-PWD-003
		[Fact]
		public void Validate_UppercaseDigitsAndSymbol_ReturnsSuccess()
		{
			// Arrange
			var validator = new PasswordValidator();
			string password = "ABCDEF12!";

			// Act
			var result = validator.Validate(password);

			// Assert
			Assert.NotNull(result);
			Assert.True(result.IsValid);
			Assert.Equal(string.Empty, result.Message);
		}

		// UT-SV-PWD-004
		[Fact]
		public void Validate_OneLetterOneDigitAndSymbols_ReturnsSuccess()
		{
			// Arrange
			var validator = new PasswordValidator();
			string password = "a1!@#$%^";

			// Act
			var result = validator.Validate(password);

			// Assert
			Assert.NotNull(result);
			Assert.True(result.IsValid);
			Assert.Equal(string.Empty, result.Message);
		}

		// UT-SV-PWD-005
		[Fact]
		public void Validate_NullPassword_ReturnsEmptyOrWhitespaceFailure()
		{
			// Arrange
			var validator = new PasswordValidator();
			string password = null!;

			// Act
			var result = validator.Validate(password);

			// Assert
			Assert.NotNull(result);
			Assert.False(result.IsValid);
			Assert.Equal("Password cannot be empty or whitespace.", result.Message);
		}

		// UT-SV-PWD-006
		[Fact]
		public void Validate_EmptyPassword_ReturnsEmptyOrWhitespaceFailure()
		{
			// Arrange
			var validator = new PasswordValidator();
			string password = "";

			// Act
			var result = validator.Validate(password);

			// Assert
			Assert.NotNull(result);
			Assert.False(result.IsValid);
			Assert.Equal("Password cannot be empty or whitespace.", result.Message);
		}

		// UT-SV-PWD-007
		[Fact]
		public void Validate_SpacesOnly_ReturnsEmptyOrWhitespaceFailure()
		{
			// Arrange
			var validator = new PasswordValidator();
			string password = "        ";

			// Act
			var result = validator.Validate(password);

			// Assert
			Assert.NotNull(result);
			Assert.False(result.IsValid);
			Assert.Equal("Password cannot be empty or whitespace.", result.Message);
		}

		// UT-SV-PWD-008
		[Fact]
		public void Validate_WhitespaceOnly_ReturnsEmptyOrWhitespaceFailure()
		{
			// Arrange
			var validator = new PasswordValidator();
			string password = "\t\r\n";

			// Act
			var result = validator.Validate(password);

			// Assert
			Assert.NotNull(result);
			Assert.False(result.IsValid);
			Assert.Equal("Password cannot be empty or whitespace.", result.Message);
		}

		// UT-SV-PWD-009
		[Fact]
		public void Validate_SevenCharacters_ReturnsMinimumLengthFailure()
		{
			// Arrange
			var validator = new PasswordValidator();
			string password = "Abc1234";

			// Act
			var result = validator.Validate(password);

			// Assert
			Assert.NotNull(result);
			Assert.False(result.IsValid);
			Assert.Equal("Password must be at least 8 characters long.", result.Message);
		}

		// UT-SV-PWD-010
		[Fact]
		public void Validate_TooShortAndNoDigit_ReturnsMinimumLengthFailure()
		{
			// Arrange
			var validator = new PasswordValidator();
			string password = "A";

			// Act
			var result = validator.Validate(password);

			// Assert
			Assert.NotNull(result);
			Assert.False(result.IsValid);
			Assert.Equal("Password must be at least 8 characters long.", result.Message);
		}

		// UT-SV-PWD-011
		[Fact]
		public void Validate_DigitsOnly_ReturnsMissingLetterFailure()
		{
			// Arrange
			var validator = new PasswordValidator();
			string password = "12345678";

			// Act
			var result = validator.Validate(password);

			// Assert
			Assert.NotNull(result);
			Assert.False(result.IsValid);
			Assert.Equal("Password must contain at least one letter.", result.Message);
		}

		// UT-SV-PWD-012
		[Fact]
		public void Validate_SymbolsOnly_ReturnsMissingLetterFailure()
		{
			// Arrange
			var validator = new PasswordValidator();
			string password = "!@#$%^&*";

			// Act
			var result = validator.Validate(password);

			// Assert
			Assert.NotNull(result);
			Assert.False(result.IsValid);
			Assert.Equal("Password must contain at least one letter.", result.Message);
		}

		// UT-SV-PWD-013
		[Fact]
		public void Validate_LettersOnly_ReturnsMissingDigitFailure()
		{
			// Arrange
			var validator = new PasswordValidator();
			string password = "Abcdefgh";

			// Act
			var result = validator.Validate(password);

			// Assert
			Assert.NotNull(result);
			Assert.False(result.IsValid);
			Assert.Equal("Password must contain at least one digit.", result.Message);
		}

		// UT-SV-PWD-014
		[Fact]
		public void Validate_LettersAndSymbolsOnly_ReturnsMissingDigitFailure()
		{
			// Arrange
			var validator = new PasswordValidator();
			string password = "Abcdefg!";

			// Act
			var result = validator.Validate(password);

			// Assert
			Assert.NotNull(result);
			Assert.False(result.IsValid);
			Assert.Equal("Password must contain at least one digit.", result.Message);
		}

		// UT-SV-PWD-015
		[Fact]
		public void Validate_EmbeddedSpace_ReturnsSpaceFailure()
		{
			// Arrange
			var validator = new PasswordValidator();
			string password = "Abc 1234";

			// Act
			var result = validator.Validate(password);

			// Assert
			Assert.NotNull(result);
			Assert.False(result.IsValid);
			Assert.Equal("Password cannot contain spaces.", result.Message);
		}

		// UT-SV-PWD-016
		[Fact]
		public void Validate_LeadingSpace_ReturnsSpaceFailure()
		{
			// Arrange
			var validator = new PasswordValidator();
			string password = " Abc1234";

			// Act
			var result = validator.Validate(password);

			// Assert
			Assert.NotNull(result);
			Assert.False(result.IsValid);
			Assert.Equal("Password cannot contain spaces.", result.Message);
		}

		// UT-SV-PWD-017
		[Fact]
		public void Validate_TrailingSpace_ReturnsSpaceFailure()
		{
			// Arrange
			var validator = new PasswordValidator();
			string password = "Abc1234 ";

			// Act
			var result = validator.Validate(password);

			// Assert
			Assert.NotNull(result);
			Assert.False(result.IsValid);
			Assert.Equal("Password cannot contain spaces.", result.Message);
		}

		// UT-SV-PWD-018
		[Fact]
		public void Validate_NoDigitAndSpace_ReturnsMissingDigitFailure()
		{
			// Arrange
			var validator = new PasswordValidator();
			string password = "Abcdefg ";

			// Act
			var result = validator.Validate(password);

			// Assert
			Assert.NotNull(result);
			Assert.False(result.IsValid);
			Assert.Equal("Password must contain at least one digit.", result.Message);
		}

	}
}
