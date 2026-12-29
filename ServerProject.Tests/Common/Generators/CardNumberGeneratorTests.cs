using ServerProject.Common;

namespace ServerProject.Tests.Common.Generators
{
	public class CardNumberGeneratorTests
	{
		private const int GenerationCount = 100;

		// UT-SV-CARDGEN-001
		[Fact]
		public void Generate_NoArguments_ReturnsSixteenCharacters()
		{
			// Arrange
			ICardNumberGenerator generator = new CardNumberGenerator();

			for (var i = 0; i < GenerationCount; i++)
			{
				// Act
				var result = generator.Generate();

				// Assert
				Assert.NotNull(result);
				Assert.Equal(16, result.Length);
			}
		}

		// UT-SV-CARDGEN-002
		[Fact]
		public void Generate_NoArguments_ReturnsAsciiDigitsOnly()
		{
			// Arrange
			ICardNumberGenerator generator = new CardNumberGenerator();

			for (var i = 0; i < GenerationCount; i++)
			{
				// Act
				var result = generator.Generate();

				// Assert
				Assert.NotNull(result);
				Assert.Equal(16, result.Length);
				Assert.All(result, digit => Assert.InRange(digit, '0', '9'));
			}
		}

		// UT-SV-CARDGEN-003
		[Fact]
		public void Generate_NoArguments_ReturnsNonZeroLeadingDigit()
		{
			// Arrange
			ICardNumberGenerator generator = new CardNumberGenerator();

			for (var i = 0; i < GenerationCount; i++)
			{
				// Act
				var result = generator.Generate();

				// Assert
				Assert.NotNull(result);
				Assert.Equal(16, result.Length);
				Assert.InRange(result[0], '1', '9');
			}
		}
	}
}