using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class ReplaceCardResultDtoTests
	{
		// UT-SV-DTOREPLACECARD-001
		[Fact]
		public void SuccessDto_ValidCard_ReturnsSuccessState()
		{
			// Arrange
			var cardA = new CardDto
			{
				CardId = 3000000001L,
				AccountId = 8001L,
				MaskedCardNumber = "**** **** **** 1234",
				ExpiryYear = 2030,
				ExpiryMonth = 6,
				CardType = CardType.ATM,
				Status = CardStatus.Active
			};

			// Act
			var dto = ReplaceCardResultDto.SuccessDto(4000000001L, cardA);

			// Assert
			Assert.IsType<ReplaceCardResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.Equal(4000000001L, dto.OldCardId);
			Assert.NotNull(dto.Card);
			Assert.Same(dto.Card, cardA);
			Assert.Equal(3000000001L, dto.Card.CardId);
			Assert.Equal(8001L, dto.Card.AccountId);
			Assert.Equal("**** **** **** 1234", dto.Card.MaskedCardNumber);
			Assert.Equal((short)2030, dto.Card.ExpiryYear);
			Assert.Equal((short)6, dto.Card.ExpiryMonth);
			Assert.Equal(CardType.ATM, dto.Card.CardType);
			Assert.Equal(CardStatus.Active, dto.Card.Status);
		}

		// UT-SV-DTOREPLACECARD-002
		[Fact]
		public void Failure_CardAlreadyReplaced_ReturnsFailureState()
		{
			// Act
			var dto = ReplaceCardResultDto.Failure((int)CardErrorCode.CardAlreadyReplaced, "The card has already been replaced.");

			// Assert
			Assert.IsType<ReplaceCardResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(5031, dto.Code);
			Assert.Equal("The card has already been replaced.", dto.Message);
			Assert.Equal(0L, dto.OldCardId);
			Assert.NotNull(dto.Card);
			Assert.Equal(0L, dto.Card.CardId);
			Assert.Equal(0L, dto.Card.AccountId);
			Assert.Equal(string.Empty, dto.Card.MaskedCardNumber);
			Assert.Equal((short)0, dto.Card.ExpiryYear);
			Assert.Equal((short)0, dto.Card.ExpiryMonth);
			Assert.Equal(CardType.Debit, dto.Card.CardType);
			Assert.Equal(CardStatus.Active, dto.Card.Status);
		}

		// UT-SV-DTOREPLACECARD-003
		[Fact]
		public void Failure_CardNumberConflict_ReturnsFailureState()
		{
			// Act
			var dto = ReplaceCardResultDto.Failure((int)CardErrorCode.CardNumberConflict, "The generated card number already exists.");

			// Assert
			Assert.IsType<ReplaceCardResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(5013, dto.Code);
			Assert.Equal("The generated card number already exists.", dto.Message);
			Assert.Equal(0L, dto.OldCardId);
			Assert.NotNull(dto.Card);
			Assert.Equal(0L, dto.Card.CardId);
			Assert.Equal(0L, dto.Card.AccountId);
			Assert.Equal(string.Empty, dto.Card.MaskedCardNumber);
			Assert.Equal((short)0, dto.Card.ExpiryYear);
			Assert.Equal((short)0, dto.Card.ExpiryMonth);
			Assert.Equal(CardType.Debit, dto.Card.CardType);
			Assert.Equal(CardStatus.Active, dto.Card.Status);
		}

		// UT-SV-DTOREPLACECARD-004
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Arrange
			var cardA = new CardDto
			{
				CardId = 3000000001L,
				AccountId = 8001L,
				MaskedCardNumber = "**** **** **** 1234",
				ExpiryYear = 2030,
				ExpiryMonth = 6,
				CardType = CardType.ATM,
				Status = CardStatus.Active
			};

			var cardB = new CardDto
			{
				CardId = 3000000002L,
				AccountId = 8002L,
				MaskedCardNumber = "**** **** **** 5678",
				ExpiryYear = 2031,
				ExpiryMonth = 12,
				CardType = CardType.Debit,
				Status = CardStatus.Active
			};

			// Act
			var s1 = ReplaceCardResultDto.SuccessDto(4000000001L, cardA);
			var f1 = ReplaceCardResultDto.Failure((int)CardErrorCode.CardAlreadyReplaced, "The card has already been replaced.");
			var s2 = ReplaceCardResultDto.SuccessDto(4000000002L, cardB);
			var f2 = ReplaceCardResultDto.Failure((int)CardErrorCode.CardNumberConflict, "The generated card number already exists.");

			// Assert
			Assert.NotSame(s1, f1);
			Assert.NotSame(s1, s2);
			Assert.NotSame(s1, f2);
			Assert.NotSame(f1, s2);
			Assert.NotSame(f1, f2);
			Assert.NotSame(s2, f2);
			Assert.NotSame(s1.Card, f1.Card);
			Assert.NotSame(s1.Card, s2.Card);
			Assert.NotSame(s1.Card, f2.Card);
			Assert.NotSame(f1.Card, s2.Card);
			Assert.NotSame(f1.Card, f2.Card);
			Assert.NotSame(s2.Card, f2.Card);
			Assert.IsType<ReplaceCardResultDto>(s1);
			Assert.True(s1.Success);
			Assert.Equal(0, s1.Code);
			Assert.Null(s1.Message);
			Assert.Equal(4000000001L, s1.OldCardId);
			Assert.NotNull(s1.Card);
			Assert.Same(s1.Card, cardA);
			Assert.Equal(3000000001L, s1.Card.CardId);
			Assert.Equal(8001L, s1.Card.AccountId);
			Assert.Equal("**** **** **** 1234", s1.Card.MaskedCardNumber);
			Assert.Equal((short)2030, s1.Card.ExpiryYear);
			Assert.Equal((short)6, s1.Card.ExpiryMonth);
			Assert.Equal(CardType.ATM, s1.Card.CardType);
			Assert.Equal(CardStatus.Active, s1.Card.Status);
			Assert.IsType<ReplaceCardResultDto>(f1);
			Assert.False(f1.Success);
			Assert.Equal(5031, f1.Code);
			Assert.Equal("The card has already been replaced.", f1.Message);
			Assert.Equal(0L, f1.OldCardId);
			Assert.NotNull(f1.Card);
			Assert.Equal(0L, f1.Card.CardId);
			Assert.Equal(0L, f1.Card.AccountId);
			Assert.Equal(string.Empty, f1.Card.MaskedCardNumber);
			Assert.Equal((short)0, f1.Card.ExpiryYear);
			Assert.Equal((short)0, f1.Card.ExpiryMonth);
			Assert.Equal(CardType.Debit, f1.Card.CardType);
			Assert.Equal(CardStatus.Active, f1.Card.Status);
			Assert.IsType<ReplaceCardResultDto>(s2);
			Assert.True(s2.Success);
			Assert.Equal(0, s2.Code);
			Assert.Null(s2.Message);
			Assert.Equal(4000000002L, s2.OldCardId);
			Assert.NotNull(s2.Card);
			Assert.Same(s2.Card, cardB);
			Assert.Equal(3000000002L, s2.Card.CardId);
			Assert.Equal(8002L, s2.Card.AccountId);
			Assert.Equal("**** **** **** 5678", s2.Card.MaskedCardNumber);
			Assert.Equal((short)2031, s2.Card.ExpiryYear);
			Assert.Equal((short)12, s2.Card.ExpiryMonth);
			Assert.Equal(CardType.Debit, s2.Card.CardType);
			Assert.Equal(CardStatus.Active, s2.Card.Status);
			Assert.IsType<ReplaceCardResultDto>(f2);
			Assert.False(f2.Success);
			Assert.Equal(5013, f2.Code);
			Assert.Equal("The generated card number already exists.", f2.Message);
			Assert.Equal(0L, f2.OldCardId);
			Assert.NotNull(f2.Card);
			Assert.Equal(0L, f2.Card.CardId);
			Assert.Equal(0L, f2.Card.AccountId);
			Assert.Equal(string.Empty, f2.Card.MaskedCardNumber);
			Assert.Equal((short)0, f2.Card.ExpiryYear);
			Assert.Equal((short)0, f2.Card.ExpiryMonth);
			Assert.Equal(CardType.Debit, f2.Card.CardType);
			Assert.Equal(CardStatus.Active, f2.Card.Status);
		}
	}
}