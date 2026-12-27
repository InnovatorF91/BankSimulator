using System.Security.Cryptography;
using ServerProject.Common;

namespace ServerProject.Tests.Common.Security
{
	public class CryptoRepositoryTests
	{
		// UT-SV-CRYPTO-001
		[Fact]
		public void Hash_UserPassword_DefaultOptions_ReturnsPbkdf2Hash()
		{
			// Arrange
			var option = new HashOption();
			var repository = new CryptoRepository(option);
			string input = "Test1234";
			HashProfile? profile = HashProfile.UserPassword;

			// Act
			var result = repository.Hash(input, profile);

			// Assert
			var parts = result.Split('.');
			Assert.Equal(4, parts.Length);
			Assert.Equal("PBKDF2-SHA256", parts[0]);
			Assert.Equal("10000", parts[1]);
			var salt = Convert.FromBase64String(parts[2]);
			Assert.Equal(16, salt.Length);
			Assert.Equal(32, Convert.FromBase64String(parts[3]).Length);
			var expectedKey = Rfc2898DeriveBytes.Pbkdf2(input, salt, 10000, HashAlgorithmName.SHA256, 32);
			Assert.Equal(Convert.ToBase64String(expectedKey), parts[3]);
		}

		// UT-SV-CRYPTO-002
		[Fact]
		public void Hash_CardPin_DefaultOptions_ReturnsPbkdf2Hash()
		{
			// Arrange
			var option = new HashOption();
			var repository = new CryptoRepository(option);
			string input = "1234";
			HashProfile? profile = HashProfile.CardPIN;

			// Act
			var result = repository.Hash(input, profile);

			// Assert
			var parts = result.Split('.');
			Assert.Equal(4, parts.Length);
			Assert.Equal("PBKDF2-SHA256", parts[0]);
			Assert.Equal("1000", parts[1]);
			var salt = Convert.FromBase64String(parts[2]);
			Assert.Equal(8, salt.Length);
			Assert.Equal(32, Convert.FromBase64String(parts[3]).Length);
			var expectedKey = Rfc2898DeriveBytes.Pbkdf2(input, salt, 1000, HashAlgorithmName.SHA256, 32);
			Assert.Equal(Convert.ToBase64String(expectedKey), parts[3]);
		}

		// UT-SV-CRYPTO-003
		[Fact]
		public void Hash_RefreshToken_DefaultOptions_ReturnsSha256Hash()
		{
			// Arrange
			var option = new HashOption();
			var repository = new CryptoRepository(option);
			string input = "rt:refresh-token-test";
			HashProfile? profile = HashProfile.RefreshToken;

			// Act
			var result = repository.Hash(input, profile);

			// Assert
			var parts = result.Split('.');
			Assert.Equal(4, parts.Length);
			Assert.Equal("SHA256", parts[0]);
			Assert.Equal("2000", parts[1]);
			Assert.Equal(string.Empty, parts[2]);
			Assert.Equal(32, Convert.FromBase64String(parts[3]).Length);
			Assert.Equal("RQdtYf5IdYr8iKqcJu3Iobrm6v7AOC1XQ/tpft7Tuz4=", parts[3]);
		}

		// UT-SV-CRYPTO-004
		[Fact]
		public void Hash_PasswordResetToken_DefaultOptions_ReturnsSha256Hash()
		{
			// Arrange
			var option = new HashOption();
			var repository = new CryptoRepository(option);
			string input = "prt:reset-token-test";
			HashProfile? profile = HashProfile.PasswordResetToken;

			// Act
			var result = repository.Hash(input, profile);

			// Assert
			var parts = result.Split('.');
			Assert.Equal(4, parts.Length);
			Assert.Equal("SHA256", parts[0]);
			Assert.Equal("2000", parts[1]);
			Assert.Equal(string.Empty, parts[2]);
			Assert.Equal(32, Convert.FromBase64String(parts[3]).Length);
			Assert.Equal("0TWQIr8dcIdBRnk2M28eZRQUQZUx60FnKlt3ZYll6PI=", parts[3]);
		}

		// UT-SV-CRYPTO-005
		[Fact]
		public void Hash_NullProfile_WithSalt_ReturnsConfiguredPbkdf2Hash()
		{
			// Arrange
			var option = new HashOption { Algorithm = "PBKDF2-SHA256", Iterations = 1200, SaltByte = 12 };
			var repository = new CryptoRepository(option);
			string input = "Test1234";
			HashProfile? profile = null;

			// Act
			var result = repository.Hash(input, profile);

			// Assert
			var parts = result.Split('.');
			Assert.Equal(4, parts.Length);
			Assert.Equal("PBKDF2-SHA256", parts[0]);
			Assert.Equal("1200", parts[1]);
			var salt = Convert.FromBase64String(parts[2]);
			Assert.Equal(12, salt.Length);
			Assert.Equal(32, Convert.FromBase64String(parts[3]).Length);
			var expectedKey = Rfc2898DeriveBytes.Pbkdf2(input, salt, 1200, HashAlgorithmName.SHA256, 32);
			Assert.Equal(Convert.ToBase64String(expectedKey), parts[3]);
		}

		// UT-SV-CRYPTO-006
		[Fact]
		public void Hash_NullProfile_WithoutSalt_ReturnsConfiguredSha256Hash()
		{
			// Arrange
			var option = new HashOption { SaltByte = 0 };
			var repository = new CryptoRepository(option);
			string input = "fallback-token";
			HashProfile? profile = null;

			// Act
			var result = repository.Hash(input, profile);

			// Assert
			var parts = result.Split('.');
			Assert.Equal(4, parts.Length);
			Assert.Equal("SHA256", parts[0]);
			Assert.Equal("10000", parts[1]);
			Assert.Equal(string.Empty, parts[2]);
			Assert.Equal(32, Convert.FromBase64String(parts[3]).Length);
			Assert.Equal("qezhT388frtv8T/bJvyrpUSdEb3a6wYQQXWPb8Rqvao=", parts[3]);
		}

		// UT-SV-CRYPTO-007
		[Fact]
		public void Hash_UserPassword_CustomOptions_UsesConfiguredIterationsAndSalt()
		{
			// Arrange
			var option = new HashOption { Iterations = 1200, SaltByte = 12 };
			var repository = new CryptoRepository(option);
			string input = "Test1234";
			HashProfile? profile = HashProfile.UserPassword;

			// Act
			var result = repository.Hash(input, profile);

			// Assert
			var parts = result.Split('.');
			Assert.Equal(4, parts.Length);
			Assert.Equal("PBKDF2-SHA256", parts[0]);
			Assert.Equal("1200", parts[1]);
			var salt = Convert.FromBase64String(parts[2]);
			Assert.Equal(12, salt.Length);
			Assert.Equal(32, Convert.FromBase64String(parts[3]).Length);
			var expectedKey = Rfc2898DeriveBytes.Pbkdf2(input, salt, 1200, HashAlgorithmName.SHA256, 32);
			Assert.Equal(Convert.ToBase64String(expectedKey), parts[3]);
		}

		// UT-SV-CRYPTO-008
		[Fact]
		public void Hash_CardPin_CustomIterations_UsesTruncatedDivision()
		{
			// Arrange
			var option = new HashOption { Iterations = 1234, SaltByte = 12 };
			var repository = new CryptoRepository(option);
			string input = "1234";
			HashProfile? profile = HashProfile.CardPIN;

			// Act
			var result = repository.Hash(input, profile);

			// Assert
			var parts = result.Split('.');
			Assert.Equal(4, parts.Length);
			Assert.Equal("PBKDF2-SHA256", parts[0]);
			Assert.Equal("123", parts[1]);
			var salt = Convert.FromBase64String(parts[2]);
			Assert.Equal(8, salt.Length);
			Assert.Equal(32, Convert.FromBase64String(parts[3]).Length);
			var expectedKey = Rfc2898DeriveBytes.Pbkdf2(input, salt, 123, HashAlgorithmName.SHA256, 32);
			Assert.Equal(Convert.ToBase64String(expectedKey), parts[3]);
		}

		// UT-SV-CRYPTO-009
		[Fact]
		public void Hash_RefreshToken_CustomIterations_UsesTruncatedDivision()
		{
			// Arrange
			var option = new HashOption { Iterations = 1234, SaltByte = 12 };
			var repository = new CryptoRepository(option);
			string input = "rt:refresh-token-test";
			HashProfile? profile = HashProfile.RefreshToken;

			// Act
			var result = repository.Hash(input, profile);

			// Assert
			var parts = result.Split('.');
			Assert.Equal(4, parts.Length);
			Assert.Equal("SHA256", parts[0]);
			Assert.Equal("246", parts[1]);
			Assert.Equal(string.Empty, parts[2]);
			Assert.Equal(32, Convert.FromBase64String(parts[3]).Length);
			Assert.Equal("RQdtYf5IdYr8iKqcJu3Iobrm6v7AOC1XQ/tpft7Tuz4=", parts[3]);
		}

		// UT-SV-CRYPTO-010
		[Fact]
		public void Verify_Pbkdf2Hash_MatchingInput_ReturnsTrue()
		{
			// Arrange
			var option = new HashOption();
			var repository = new CryptoRepository(option);
			string hash = "PBKDF2-SHA256.10000.AAECAwQFBgcICQoLDA0ODw==.4cbs0mLQ5kx29HDX+tzf1XVQc0j1X1xSxmbkcRseIBo=";
			string input = "Test1234";

			// Act
			var result = repository.Verify(hash, input);

			// Assert
			Assert.True(result);
		}

		// UT-SV-CRYPTO-011
		[Fact]
		public void Verify_Pbkdf2Hash_DifferentInput_ReturnsFalse()
		{
			// Arrange
			var option = new HashOption();
			var repository = new CryptoRepository(option);
			string hash = "PBKDF2-SHA256.10000.AAECAwQFBgcICQoLDA0ODw==.4cbs0mLQ5kx29HDX+tzf1XVQc0j1X1xSxmbkcRseIBo=";
			string input = "Wrong1234";

			// Act
			var result = repository.Verify(hash, input);

			// Assert
			Assert.False(result);
		}

		// UT-SV-CRYPTO-012
		[Fact]
		public void Verify_Sha256Hash_MatchingInput_ReturnsTrue()
		{
			// Arrange
			var option = new HashOption();
			var repository = new CryptoRepository(option);
			string hash = "SHA256.2000..RQdtYf5IdYr8iKqcJu3Iobrm6v7AOC1XQ/tpft7Tuz4=";
			string input = "rt:refresh-token-test";

			// Act
			var result = repository.Verify(hash, input);

			// Assert
			Assert.True(result);
		}

		// UT-SV-CRYPTO-013
		[Fact]
		public void Verify_Sha256Hash_DifferentInput_ReturnsFalse()
		{
			// Arrange
			var option = new HashOption();
			var repository = new CryptoRepository(option);
			string hash = "SHA256.2000..RQdtYf5IdYr8iKqcJu3Iobrm6v7AOC1XQ/tpft7Tuz4=";
			string input = "rt:other-token";

			// Act
			var result = repository.Verify(hash, input);

			// Assert
			Assert.False(result);
		}

		// UT-SV-CRYPTO-014
		[Fact]
		public void Verify_ThreeParts_ReturnsFalse()
		{
			// Arrange
			var option = new HashOption();
			var repository = new CryptoRepository(option);
			string hash = "SHA256.2000.RQdtYf5IdYr8iKqcJu3Iobrm6v7AOC1XQ/tpft7Tuz4=";
			string input = "rt:refresh-token-test";

			// Act
			var result = repository.Verify(hash, input);

			// Assert
			Assert.False(result);
		}

		// UT-SV-CRYPTO-015
		[Fact]
		public void Verify_FiveParts_ReturnsFalse()
		{
			// Arrange
			var option = new HashOption();
			var repository = new CryptoRepository(option);
			string hash = "SHA256.2000..RQdtYf5IdYr8iKqcJu3Iobrm6v7AOC1XQ/tpft7Tuz4=.extra";
			string input = "rt:refresh-token-test";

			// Act
			var result = repository.Verify(hash, input);

			// Assert
			Assert.False(result);
		}

		// UT-SV-CRYPTO-016
		[Fact]
		public void Verify_TamperedSha256Key_ReturnsFalse()
		{
			// Arrange
			var option = new HashOption();
			var repository = new CryptoRepository(option);
			string hash = "SHA256.2000..RAdtYf5IdYr8iKqcJu3Iobrm6v7AOC1XQ/tpft7Tuz4=";
			string input = "rt:refresh-token-test";

			// Act
			var result = repository.Verify(hash, input);

			// Assert
			Assert.False(result);
		}

		// UT-SV-CRYPTO-017
		[Fact]
		public void Verify_NonNumericIterations_ThrowsFormatException()
		{
			// Arrange
			var option = new HashOption();
			var repository = new CryptoRepository(option);
			string hash = "SHA256.invalid..RQdtYf5IdYr8iKqcJu3Iobrm6v7AOC1XQ/tpft7Tuz4=";
			string input = "rt:refresh-token-test";

			// Act / Assert
			Assert.Throws<FormatException>(() => repository.Verify(hash, input));
		}

		// UT-SV-CRYPTO-018
		[Fact]
		public void Verify_OverflowIterations_ThrowsOverflowException()
		{
			// Arrange
			var option = new HashOption();
			var repository = new CryptoRepository(option);
			string hash = "SHA256.2147483648..RQdtYf5IdYr8iKqcJu3Iobrm6v7AOC1XQ/tpft7Tuz4=";
			string input = "rt:refresh-token-test";

			// Act / Assert
			Assert.Throws<OverflowException>(() => repository.Verify(hash, input));
		}

		// UT-SV-CRYPTO-019
		[Fact]
		public void Verify_InvalidKeyBase64_ThrowsFormatException()
		{
			// Arrange
			var option = new HashOption();
			var repository = new CryptoRepository(option);
			string hash = "SHA256.2000..***";
			string input = "rt:refresh-token-test";

			// Act / Assert
			Assert.Throws<FormatException>(() => repository.Verify(hash, input));
		}

		// UT-SV-CRYPTO-020
		[Fact]
		public void Verify_InvalidSaltBase64_ThrowsFormatException()
		{
			// Arrange
			var option = new HashOption();
			var repository = new CryptoRepository(option);
			string hash = "PBKDF2-SHA256.10000.***.4cbs0mLQ5kx29HDX+tzf1XVQc0j1X1xSxmbkcRseIBo=";
			string input = "Test1234";

			// Act / Assert
			Assert.Throws<FormatException>(() => repository.Verify(hash, input));
		}

	}
}
