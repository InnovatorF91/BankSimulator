using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class GetMyTransactionResultDtoTests
	{
		// UT-SV-DTOGETMYTRANSACTION-001
		[Fact]
		public void SuccessDto_MultipleItems_ReturnsSameListInOrder()
		{
			// Arrange
			var itemA = new TransactionRecordDto
			{
				TransactionId = 6000000001L,
				AccountId = 4000000001L,
				TransactionType = TransactionType.Deposit,
				AmountDelta = 125.25m,
				RelatedAccount = null,
				CreatedAt = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc),
				Status = TransactionStatus.Completed,
				GroupId = null,
				Note = null,
				Currency = CurrencyCode.USD,
				BalanceBefore = 1000.50m,
				BalanceAfter = 1125.75m
			};

			var itemB = new TransactionRecordDto
			{
				TransactionId = 6000000002L,
				AccountId = 4000000002L,
				TransactionType = TransactionType.Transfer,
				AmountDelta = 100.50m,
				RelatedAccount = 4000000003L,
				CreatedAt = new DateTime(2026, 12, 20, 10, 30, 45, DateTimeKind.Utc),
				Status = TransactionStatus.Completed,
				GroupId = Guid.Parse("11111111-2222-3333-4444-555555555555"),
				Note = "Synthetic transfer",
				Currency = CurrencyCode.USD,
				BalanceBefore = 2000.50m,
				BalanceAfter = 1900.00m
			};

			var items = new List<TransactionRecordDto> { itemA, itemB };

			// Act
			var dto = GetMyTransactionResultDto.SuccessDto(items);

			// Assert
			Assert.IsType<GetMyTransactionResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.Same(items, dto.Transactions);
			Assert.Collection(dto.Transactions, element => Assert.Same(itemA, element), element => Assert.Same(itemB, element));
			Assert.Equal(6000000001L, dto.Transactions[0].TransactionId);
			Assert.Equal(4000000001L, dto.Transactions[0].AccountId);
			Assert.Equal(TransactionType.Deposit, dto.Transactions[0].TransactionType);
			Assert.Equal(125.25m, dto.Transactions[0].AmountDelta);
			Assert.Null(dto.Transactions[0].RelatedAccount);
			Assert.Equal(new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc), dto.Transactions[0].CreatedAt);
			Assert.Equal(DateTimeKind.Utc, dto.Transactions[0].CreatedAt.Kind);
			Assert.Equal(TransactionStatus.Completed, dto.Transactions[0].Status);
			Assert.Null(dto.Transactions[0].GroupId);
			Assert.Null(dto.Transactions[0].Note);
			Assert.Equal(CurrencyCode.USD, dto.Transactions[0].Currency);
			Assert.Equal(1000.50m, dto.Transactions[0].BalanceBefore);
			Assert.Equal(1125.75m, dto.Transactions[0].BalanceAfter);
			Assert.Equal(6000000002L, dto.Transactions[1].TransactionId);
			Assert.Equal(4000000002L, dto.Transactions[1].AccountId);
			Assert.Equal(TransactionType.Transfer, dto.Transactions[1].TransactionType);
			Assert.Equal(100.50m, dto.Transactions[1].AmountDelta);
			Assert.Equal<long?>(4000000003L, dto.Transactions[1].RelatedAccount);
			Assert.Equal(new DateTime(2026, 12, 20, 10, 30, 45, DateTimeKind.Utc), dto.Transactions[1].CreatedAt);
			Assert.Equal(DateTimeKind.Utc, dto.Transactions[1].CreatedAt.Kind);
			Assert.Equal(TransactionStatus.Completed, dto.Transactions[1].Status);
			Assert.Equal<Guid?>(Guid.Parse("11111111-2222-3333-4444-555555555555"), dto.Transactions[1].GroupId);
			Assert.Equal("Synthetic transfer", dto.Transactions[1].Note);
			Assert.Equal(CurrencyCode.USD, dto.Transactions[1].Currency);
			Assert.Equal(2000.50m, dto.Transactions[1].BalanceBefore);
			Assert.Equal(1900.00m, dto.Transactions[1].BalanceAfter);
		}

		// UT-SV-DTOGETMYTRANSACTION-002
		[Fact]
		public void SuccessDto_EmptyList_ReturnsSuccessState()
		{
			// Arrange
			var items = new List<TransactionRecordDto>();

			// Act
			var dto = GetMyTransactionResultDto.SuccessDto(items);

			// Assert
			Assert.IsType<GetMyTransactionResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.Same(items, dto.Transactions);
			Assert.NotNull(dto.Transactions);
			Assert.Empty(dto.Transactions);
		}

		// UT-SV-DTOGETMYTRANSACTION-003
		[Fact]
		public void Failure_ValidationFailed_ReturnsFailureState()
		{
			// Act
			var dto = GetMyTransactionResultDto.Failure((int)TransactionErrorCode.ValidationFailed, "Request cannot be null.");

			// Assert
			Assert.IsType<GetMyTransactionResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(4000, dto.Code);
			Assert.Equal("Request cannot be null.", dto.Message);
			Assert.NotNull(dto.Transactions);
			Assert.Empty(dto.Transactions);
		}

		// UT-SV-DTOGETMYTRANSACTION-004
		[Fact]
		public void Failure_UnableToOperateDb_ReturnsFailureState()
		{
			// Act
			var dto = GetMyTransactionResultDto.Failure((int)TransactionErrorCode.UnableToOperateDb, "A database error occurred during the operation.");

			// Assert
			Assert.IsType<GetMyTransactionResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(3099, dto.Code);
			Assert.Equal("A database error occurred during the operation.", dto.Message);
			Assert.NotNull(dto.Transactions);
			Assert.Empty(dto.Transactions);
		}

		// UT-SV-DTOGETMYTRANSACTION-005
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Arrange
			var itemA = new TransactionRecordDto
			{
				TransactionId = 6000000001L,
				AccountId = 4000000001L,
				TransactionType = TransactionType.Deposit,
				AmountDelta = 125.25m,
				RelatedAccount = null,
				CreatedAt = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc),
				Status = TransactionStatus.Completed,
				GroupId = null,
				Note = null,
				Currency = CurrencyCode.USD,
				BalanceBefore = 1000.50m,
				BalanceAfter = 1125.75m
			};

			var itemB = new TransactionRecordDto
			{
				TransactionId = 6000000002L,
				AccountId = 4000000002L,
				TransactionType = TransactionType.Transfer,
				AmountDelta = 100.50m,
				RelatedAccount = 4000000003L,
				CreatedAt = new DateTime(2026, 12, 20, 10, 30, 45, DateTimeKind.Utc),
				Status = TransactionStatus.Completed,
				GroupId = Guid.Parse("11111111-2222-3333-4444-555555555555"),
				Note = "Synthetic transfer",
				Currency = CurrencyCode.USD,
				BalanceBefore = 2000.50m,
				BalanceAfter = 1900.00m
			};

			var itemsA = new List<TransactionRecordDto> { itemA };
			var itemsB = new List<TransactionRecordDto> { itemB };

			// Act
			var s1 = GetMyTransactionResultDto.SuccessDto(itemsA);
			var f1 = GetMyTransactionResultDto.Failure((int)TransactionErrorCode.ValidationFailed, "Request cannot be null.");
			var s2 = GetMyTransactionResultDto.SuccessDto(itemsB);
			var f2 = GetMyTransactionResultDto.Failure((int)TransactionErrorCode.UnableToOperateDb, "A database error occurred during the operation.");

			// Assert
			Assert.NotSame(s1, f1);
			Assert.NotSame(s1, s2);
			Assert.NotSame(s1, f2);
			Assert.NotSame(f1, s2);
			Assert.NotSame(f1, f2);
			Assert.NotSame(s2, f2);
			Assert.NotSame(s1.Transactions, f1.Transactions);
			Assert.NotSame(s1.Transactions, s2.Transactions);
			Assert.NotSame(s1.Transactions, f2.Transactions);
			Assert.NotSame(f1.Transactions, s2.Transactions);
			Assert.NotSame(f1.Transactions, f2.Transactions);
			Assert.NotSame(s2.Transactions, f2.Transactions);
			Assert.IsType<GetMyTransactionResultDto>(s1);
			Assert.True(s1.Success);
			Assert.Equal(0, s1.Code);
			Assert.Null(s1.Message);
			Assert.Same(itemsA, s1.Transactions);
			Assert.Same(itemA, Assert.Single(s1.Transactions));
			Assert.Equal(6000000001L, s1.Transactions[0].TransactionId);
			Assert.Equal(4000000001L, s1.Transactions[0].AccountId);
			Assert.Equal(TransactionType.Deposit, s1.Transactions[0].TransactionType);
			Assert.Equal(125.25m, s1.Transactions[0].AmountDelta);
			Assert.Null(s1.Transactions[0].RelatedAccount);
			Assert.Equal(new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc), s1.Transactions[0].CreatedAt);
			Assert.Equal(DateTimeKind.Utc, s1.Transactions[0].CreatedAt.Kind);
			Assert.Equal(TransactionStatus.Completed, s1.Transactions[0].Status);
			Assert.Null(s1.Transactions[0].GroupId);
			Assert.Null(s1.Transactions[0].Note);
			Assert.Equal(CurrencyCode.USD, s1.Transactions[0].Currency);
			Assert.Equal(1000.50m, s1.Transactions[0].BalanceBefore);
			Assert.Equal(1125.75m, s1.Transactions[0].BalanceAfter);
			Assert.IsType<GetMyTransactionResultDto>(f1);
			Assert.False(f1.Success);
			Assert.Equal(4000, f1.Code);
			Assert.Equal("Request cannot be null.", f1.Message);
			Assert.NotNull(f1.Transactions);
			Assert.Empty(f1.Transactions);
			Assert.IsType<GetMyTransactionResultDto>(s2);
			Assert.True(s2.Success);
			Assert.Equal(0, s2.Code);
			Assert.Null(s2.Message);
			Assert.Same(itemsB, s2.Transactions);
			Assert.Same(itemB, Assert.Single(s2.Transactions));
			Assert.Equal(6000000002L, s2.Transactions[0].TransactionId);
			Assert.Equal(4000000002L, s2.Transactions[0].AccountId);
			Assert.Equal(TransactionType.Transfer, s2.Transactions[0].TransactionType);
			Assert.Equal(100.50m, s2.Transactions[0].AmountDelta);
			Assert.Equal<long?>(4000000003L, s2.Transactions[0].RelatedAccount);
			Assert.Equal(new DateTime(2026, 12, 20, 10, 30, 45, DateTimeKind.Utc), s2.Transactions[0].CreatedAt);
			Assert.Equal(DateTimeKind.Utc, s2.Transactions[0].CreatedAt.Kind);
			Assert.Equal(TransactionStatus.Completed, s2.Transactions[0].Status);
			Assert.Equal<Guid?>(Guid.Parse("11111111-2222-3333-4444-555555555555"), s2.Transactions[0].GroupId);
			Assert.Equal("Synthetic transfer", s2.Transactions[0].Note);
			Assert.Equal(CurrencyCode.USD, s2.Transactions[0].Currency);
			Assert.Equal(2000.50m, s2.Transactions[0].BalanceBefore);
			Assert.Equal(1900.00m, s2.Transactions[0].BalanceAfter);
			Assert.IsType<GetMyTransactionResultDto>(f2);
			Assert.False(f2.Success);
			Assert.Equal(3099, f2.Code);
			Assert.Equal("A database error occurred during the operation.", f2.Message);
			Assert.NotNull(f2.Transactions);
			Assert.Empty(f2.Transactions);
		}
	}
}