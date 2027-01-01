using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class GetMyCardsResultDtoTests
	{
		// UT-SV-DTOGETMYCARDS-001
		[Fact]
		public void SuccessDto_MultipleItems_ReturnsSameListInOrder()
		{
			// Arrange
			var itemA = new CardDto
			{
				CardId = 5000000001L,
				AccountId = 4000000001L,
				MaskedCardNumber = "************1234",
				ExpiryYear = (short)2029,
				ExpiryMonth = (short)6,
				CardType = CardType.ATM,
				Status = CardStatus.Active
			};

			var itemB = new CardDto
			{
				CardId = 5000000002L,
				AccountId = 4000000002L,
				MaskedCardNumber = "************5678",
				ExpiryYear = (short)2030,
				ExpiryMonth = (short)11,
				CardType = CardType.Debit,
				Status = CardStatus.Blocked
			};

			var items = new List<CardDto> { itemA, itemB };

			// Act
			var dto = GetMyCardsResultDto.SuccessDto(items);

			// Assert
			Assert.IsType<GetMyCardsResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.Same(items, dto.Cards);
			Assert.Collection(dto.Cards, element => Assert.Same(itemA, element), element => Assert.Same(itemB, element));
			Assert.Equal(5000000001L, dto.Cards[0].CardId);
			Assert.Equal(4000000001L, dto.Cards[0].AccountId);
			Assert.Equal("************1234", dto.Cards[0].MaskedCardNumber);
			Assert.Equal((short)2029, dto.Cards[0].ExpiryYear);
			Assert.Equal((short)6, dto.Cards[0].ExpiryMonth);
			Assert.Equal(CardType.ATM, dto.Cards[0].CardType);
			Assert.Equal(CardStatus.Active, dto.Cards[0].Status);
			Assert.Equal(5000000002L, dto.Cards[1].CardId);
			Assert.Equal(4000000002L, dto.Cards[1].AccountId);
			Assert.Equal("************5678", dto.Cards[1].MaskedCardNumber);
			Assert.Equal((short)2030, dto.Cards[1].ExpiryYear);
			Assert.Equal((short)11, dto.Cards[1].ExpiryMonth);
			Assert.Equal(CardType.Debit, dto.Cards[1].CardType);
			Assert.Equal(CardStatus.Blocked, dto.Cards[1].Status);
		}

		// UT-SV-DTOGETMYCARDS-002
		[Fact]
		public void SuccessDto_EmptyList_ReturnsSuccessState()
		{
			// Arrange
			var items = new List<CardDto>();

			// Act
			var dto = GetMyCardsResultDto.SuccessDto(items);

			// Assert
			Assert.IsType<GetMyCardsResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.Same(items, dto.Cards);
			Assert.NotNull(dto.Cards);
			Assert.Empty(dto.Cards);
		}

		// UT-SV-DTOGETMYCARDS-003
		[Fact]
		public void Failure_CustomerNotFound_ReturnsFailureState()
		{
			// Act
			var dto = GetMyCardsResultDto.Failure((int)CustomerErrorCode.CustomerNotFound, "The customer does not exist.");

			// Assert
			Assert.IsType<GetMyCardsResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1001, dto.Code);
			Assert.Equal("The customer does not exist.", dto.Message);
			Assert.NotNull(dto.Cards);
			Assert.Empty(dto.Cards);
		}

		// UT-SV-DTOGETMYCARDS-004
		[Fact]
		public void Failure_UnableToOperateDb_ReturnsFailureState()
		{
			// Act
			var dto = GetMyCardsResultDto.Failure((int)CardErrorCode.UnableToOperateDb, "A database error occurred during the operation.");

			// Assert
			Assert.IsType<GetMyCardsResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(5099, dto.Code);
			Assert.Equal("A database error occurred during the operation.", dto.Message);
			Assert.NotNull(dto.Cards);
			Assert.Empty(dto.Cards);
		}

		// UT-SV-DTOGETMYCARDS-005
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Arrange
			var itemA = new CardDto
			{
				CardId = 5000000001L,
				AccountId = 4000000001L,
				MaskedCardNumber = "************1234",
				ExpiryYear = (short)2029,
				ExpiryMonth = (short)6,
				CardType = CardType.ATM,
				Status = CardStatus.Active
			};

			var itemB = new CardDto
			{
				CardId = 5000000002L,
				AccountId = 4000000002L,
				MaskedCardNumber = "************5678",
				ExpiryYear = (short)2030,
				ExpiryMonth = (short)11,
				CardType = CardType.Debit,
				Status = CardStatus.Blocked
			};

			var itemsA = new List<CardDto> { itemA };
			var itemsB = new List<CardDto> { itemB };

			// Act
			var s1 = GetMyCardsResultDto.SuccessDto(itemsA);
			var f1 = GetMyCardsResultDto.Failure((int)CustomerErrorCode.CustomerNotFound, "The customer does not exist.");
			var s2 = GetMyCardsResultDto.SuccessDto(itemsB);
			var f2 = GetMyCardsResultDto.Failure((int)CardErrorCode.UnableToOperateDb, "A database error occurred during the operation.");

			// Assert
			Assert.NotSame(s1, f1);
			Assert.NotSame(s1, s2);
			Assert.NotSame(s1, f2);
			Assert.NotSame(f1, s2);
			Assert.NotSame(f1, f2);
			Assert.NotSame(s2, f2);
			Assert.NotSame(s1.Cards, f1.Cards);
			Assert.NotSame(s1.Cards, s2.Cards);
			Assert.NotSame(s1.Cards, f2.Cards);
			Assert.NotSame(f1.Cards, s2.Cards);
			Assert.NotSame(f1.Cards, f2.Cards);
			Assert.NotSame(s2.Cards, f2.Cards);
			Assert.IsType<GetMyCardsResultDto>(s1);
			Assert.True(s1.Success);
			Assert.Equal(0, s1.Code);
			Assert.Null(s1.Message);
			Assert.Same(itemsA, s1.Cards);
			Assert.Same(itemA, Assert.Single(s1.Cards));
			Assert.Equal(5000000001L, s1.Cards[0].CardId);
			Assert.Equal(4000000001L, s1.Cards[0].AccountId);
			Assert.Equal("************1234", s1.Cards[0].MaskedCardNumber);
			Assert.Equal((short)2029, s1.Cards[0].ExpiryYear);
			Assert.Equal((short)6, s1.Cards[0].ExpiryMonth);
			Assert.Equal(CardType.ATM, s1.Cards[0].CardType);
			Assert.Equal(CardStatus.Active, s1.Cards[0].Status);
			Assert.IsType<GetMyCardsResultDto>(f1);
			Assert.False(f1.Success);
			Assert.Equal(1001, f1.Code);
			Assert.Equal("The customer does not exist.", f1.Message);
			Assert.NotNull(f1.Cards);
			Assert.Empty(f1.Cards);
			Assert.IsType<GetMyCardsResultDto>(s2);
			Assert.True(s2.Success);
			Assert.Equal(0, s2.Code);
			Assert.Null(s2.Message);
			Assert.Same(itemsB, s2.Cards);
			Assert.Same(itemB, Assert.Single(s2.Cards));
			Assert.Equal(5000000002L, s2.Cards[0].CardId);
			Assert.Equal(4000000002L, s2.Cards[0].AccountId);
			Assert.Equal("************5678", s2.Cards[0].MaskedCardNumber);
			Assert.Equal((short)2030, s2.Cards[0].ExpiryYear);
			Assert.Equal((short)11, s2.Cards[0].ExpiryMonth);
			Assert.Equal(CardType.Debit, s2.Cards[0].CardType);
			Assert.Equal(CardStatus.Blocked, s2.Cards[0].Status);
			Assert.IsType<GetMyCardsResultDto>(f2);
			Assert.False(f2.Success);
			Assert.Equal(5099, f2.Code);
			Assert.Equal("A database error occurred during the operation.", f2.Message);
			Assert.NotNull(f2.Cards);
			Assert.Empty(f2.Cards);
		}
	}
}