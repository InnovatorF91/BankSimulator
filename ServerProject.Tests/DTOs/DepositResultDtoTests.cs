using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class DepositResultDtoTests
	{
		// UT-SV-DTODEPOSIT-001
		[Fact]
		public void SuccessDto_ValidDepositData_ReturnsSuccessState()
		{
			// Arrange
			var createdAtA = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc);

			// Act
			var dto = DepositResultDto.SuccessDto(
				5000000001L,
				4000000001L,
				125.25m,
				1000.50m,
				1125.75m,
				TransactionStatus.Completed,
				CurrencyCode.USD,
				createdAtA);

			// Assert
			Assert.IsType<DepositResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.Equal(5000000001L, dto.TransactionId);
			Assert.Equal(4000000001L, dto.AccountId);
			Assert.Equal(125.25m, dto.AmountDelta);
			Assert.Equal(1000.50m, dto.BalanceBefore);
			Assert.Equal(1125.75m, dto.BalanceAfter);
			Assert.Equal(TransactionStatus.Completed, dto.Status);
			Assert.Equal(CurrencyCode.USD, dto.Currency);
			Assert.Equal(createdAtA, dto.CreatedAt);
			Assert.Equal(DateTimeKind.Utc, dto.CreatedAt.Kind);
		}

		// UT-SV-DTODEPOSIT-002
		[Fact]
		public void Failure_ValidationFailed_ReturnsFailureState()
		{
			// Act
			var dto = DepositResultDto.Failure((int)TransactionErrorCode.ValidationFailed, "AmountDelta must be greater than 0.");

			// Assert
			Assert.IsType<DepositResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(4000, dto.Code);
			Assert.Equal("AmountDelta must be greater than 0.", dto.Message);
			Assert.Equal(0L, dto.TransactionId);
			Assert.Equal(0L, dto.AccountId);
			Assert.Equal(0m, dto.AmountDelta);
			Assert.Equal(0m, dto.BalanceBefore);
			Assert.Equal(0m, dto.BalanceAfter);
			Assert.Equal(TransactionStatus.Pending, dto.Status);
			Assert.Equal(CurrencyCode.JPY, dto.Currency);
			Assert.Equal(DateTime.MinValue, dto.CreatedAt);
			Assert.Equal(DateTimeKind.Unspecified, dto.CreatedAt.Kind);
		}

		// UT-SV-DTODEPOSIT-003
		[Fact]
		public void Failure_UnableToOperateDb_ReturnsFailureState()
		{
			// Act
			var dto = DepositResultDto.Failure((int)TransactionErrorCode.UnableToOperateDb, "A database error occurred during the operation.");

			// Assert
			Assert.IsType<DepositResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(3099, dto.Code);
			Assert.Equal("A database error occurred during the operation.", dto.Message);
			Assert.Equal(0L, dto.TransactionId);
			Assert.Equal(0L, dto.AccountId);
			Assert.Equal(0m, dto.AmountDelta);
			Assert.Equal(0m, dto.BalanceBefore);
			Assert.Equal(0m, dto.BalanceAfter);
			Assert.Equal(TransactionStatus.Pending, dto.Status);
			Assert.Equal(CurrencyCode.JPY, dto.Currency);
			Assert.Equal(DateTime.MinValue, dto.CreatedAt);
			Assert.Equal(DateTimeKind.Unspecified, dto.CreatedAt.Kind);
		}

		// UT-SV-DTODEPOSIT-004
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Arrange
			var createdAtA = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc);

			var createdAtB = new DateTime(2026, 12, 20, 10, 30, 45, DateTimeKind.Utc);

			// Act
			var s1 = DepositResultDto.SuccessDto(
				5000000001L,
				4000000001L,
				125.25m,
				1000.50m,
				1125.75m,
				TransactionStatus.Completed,
				CurrencyCode.USD,
				createdAtA);
			var f1 = DepositResultDto.Failure((int)TransactionErrorCode.ValidationFailed, "AmountDelta must be greater than 0.");
			var s2 = DepositResultDto.SuccessDto(
				5000000011L,
				4000000011L,
				72.34m,
				987.65m,
				1059.99m,
				TransactionStatus.Failed,
				CurrencyCode.EUR,
				createdAtB);
			var f2 = DepositResultDto.Failure((int)TransactionErrorCode.UnableToOperateDb, "A database error occurred during the operation.");

			// Assert
			Assert.NotSame(s1, f1);
			Assert.NotSame(s1, s2);
			Assert.NotSame(s1, f2);
			Assert.NotSame(f1, s2);
			Assert.NotSame(f1, f2);
			Assert.NotSame(s2, f2);

			Assert.IsType<DepositResultDto>(s1);
			Assert.True(s1.Success);
			Assert.Equal(0, s1.Code);
			Assert.Null(s1.Message);
			Assert.Equal(5000000001L, s1.TransactionId);
			Assert.Equal(4000000001L, s1.AccountId);
			Assert.Equal(125.25m, s1.AmountDelta);
			Assert.Equal(1000.50m, s1.BalanceBefore);
			Assert.Equal(1125.75m, s1.BalanceAfter);
			Assert.Equal(TransactionStatus.Completed, s1.Status);
			Assert.Equal(CurrencyCode.USD, s1.Currency);
			Assert.Equal(createdAtA, s1.CreatedAt);
			Assert.Equal(DateTimeKind.Utc, s1.CreatedAt.Kind);

			Assert.IsType<DepositResultDto>(f1);
			Assert.False(f1.Success);
			Assert.Equal(4000, f1.Code);
			Assert.Equal("AmountDelta must be greater than 0.", f1.Message);
			Assert.Equal(0L, f1.TransactionId);
			Assert.Equal(0L, f1.AccountId);
			Assert.Equal(0m, f1.AmountDelta);
			Assert.Equal(0m, f1.BalanceBefore);
			Assert.Equal(0m, f1.BalanceAfter);
			Assert.Equal(TransactionStatus.Pending, f1.Status);
			Assert.Equal(CurrencyCode.JPY, f1.Currency);
			Assert.Equal(DateTime.MinValue, f1.CreatedAt);
			Assert.Equal(DateTimeKind.Unspecified, f1.CreatedAt.Kind);

			Assert.IsType<DepositResultDto>(s2);
			Assert.True(s2.Success);
			Assert.Equal(0, s2.Code);
			Assert.Null(s2.Message);
			Assert.Equal(5000000011L, s2.TransactionId);
			Assert.Equal(4000000011L, s2.AccountId);
			Assert.Equal(72.34m, s2.AmountDelta);
			Assert.Equal(987.65m, s2.BalanceBefore);
			Assert.Equal(1059.99m, s2.BalanceAfter);
			Assert.Equal(TransactionStatus.Failed, s2.Status);
			Assert.Equal(CurrencyCode.EUR, s2.Currency);
			Assert.Equal(createdAtB, s2.CreatedAt);
			Assert.Equal(DateTimeKind.Utc, s2.CreatedAt.Kind);

			Assert.IsType<DepositResultDto>(f2);
			Assert.False(f2.Success);
			Assert.Equal(3099, f2.Code);
			Assert.Equal("A database error occurred during the operation.", f2.Message);
			Assert.Equal(0L, f2.TransactionId);
			Assert.Equal(0L, f2.AccountId);
			Assert.Equal(0m, f2.AmountDelta);
			Assert.Equal(0m, f2.BalanceBefore);
			Assert.Equal(0m, f2.BalanceAfter);
			Assert.Equal(TransactionStatus.Pending, f2.Status);
			Assert.Equal(CurrencyCode.JPY, f2.Currency);
			Assert.Equal(DateTime.MinValue, f2.CreatedAt);
			Assert.Equal(DateTimeKind.Unspecified, f2.CreatedAt.Kind);
		}
	}
}