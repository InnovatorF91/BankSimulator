using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class OpenAccountWithInitialDepositResultDtoTests
	{
		// UT-SV-DTOOPENACCOUNTWITHINITIALDEPOSIT-001
		[Fact]
		public void SuccessDto_ValidAccountAndDepositData_ReturnsSuccessState()
		{
			// Arrange
			var openDateA = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc);
			var transactionTimeA = new DateTime(2026, 12, 11, 10, 15, 30, DateTimeKind.Utc);

			// Act
			var dto = OpenAccountWithInitialDepositResultDto.SuccessDto(
				4000000001L,
				AccountType.Savings,
				1250.25m,
				CurrencyCode.JPY,
				AccountStatus.Active,
				openDateA,
				7000000001L,
				1250.25m,
				TransactionStatus.Completed,
				transactionTimeA);

			// Assert
			Assert.IsType<OpenAccountWithInitialDepositResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.Equal(4000000001L, dto.AccountId);
			Assert.Equal(AccountType.Savings, dto.AccountType);
			Assert.Equal(1250.25m, dto.Balance);
			Assert.Equal(CurrencyCode.JPY, dto.Currency);
			Assert.Equal(AccountStatus.Active, dto.Status);
			Assert.Equal(openDateA, dto.OpenDate);
			Assert.Equal(DateTimeKind.Utc, dto.OpenDate.Kind);
			Assert.Equal(7000000001L, dto.InitialDepositTransactionId);
			Assert.Equal(1250.25m, dto.InitialDepositAmount);
			Assert.Equal(TransactionStatus.Completed, dto.TransactionStatus);
			Assert.Equal(transactionTimeA, dto.TransactionTime);
			Assert.Equal(DateTimeKind.Utc, dto.TransactionTime.Kind);
		}

		// UT-SV-DTOOPENACCOUNTWITHINITIALDEPOSIT-002
		[Fact]
		public void Failure_InvalidInitialDepositAmount_ReturnsFailureState()
		{
			// Act
			var dto = OpenAccountWithInitialDepositResultDto.Failure((int)AccountErrorCode.InvalidInitialDepositAmount, "The initial deposit amount must be greater than zero.");

			// Assert
			Assert.IsType<OpenAccountWithInitialDepositResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(2100, dto.Code);
			Assert.Equal("The initial deposit amount must be greater than zero.", dto.Message);
			Assert.Equal(0L, dto.AccountId);
			Assert.Equal((AccountType)0, dto.AccountType);
			Assert.Equal(0m, dto.Balance);
			Assert.Equal(CurrencyCode.JPY, dto.Currency);
			Assert.Equal((AccountStatus)0, dto.Status);
			Assert.Equal(DateTime.MinValue, dto.OpenDate);
			Assert.Equal(DateTimeKind.Unspecified, dto.OpenDate.Kind);
			Assert.Equal(0L, dto.InitialDepositTransactionId);
			Assert.Equal(0m, dto.InitialDepositAmount);
			Assert.Equal(TransactionStatus.Pending, dto.TransactionStatus);
			Assert.Equal(DateTime.MinValue, dto.TransactionTime);
			Assert.Equal(DateTimeKind.Unspecified, dto.TransactionTime.Kind);
		}

		// UT-SV-DTOOPENACCOUNTWITHINITIALDEPOSIT-003
		[Fact]
		public void Failure_UnableToOperateDb_ReturnsFailureState()
		{
			// Act
			var dto = OpenAccountWithInitialDepositResultDto.Failure((int)AccountErrorCode.UnableToOperateDb, "A database error occurred during the operation.");

			// Assert
			Assert.IsType<OpenAccountWithInitialDepositResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(2999, dto.Code);
			Assert.Equal("A database error occurred during the operation.", dto.Message);
			Assert.Equal(0L, dto.AccountId);
			Assert.Equal((AccountType)0, dto.AccountType);
			Assert.Equal(0m, dto.Balance);
			Assert.Equal(CurrencyCode.JPY, dto.Currency);
			Assert.Equal((AccountStatus)0, dto.Status);
			Assert.Equal(DateTime.MinValue, dto.OpenDate);
			Assert.Equal(DateTimeKind.Unspecified, dto.OpenDate.Kind);
			Assert.Equal(0L, dto.InitialDepositTransactionId);
			Assert.Equal(0m, dto.InitialDepositAmount);
			Assert.Equal(TransactionStatus.Pending, dto.TransactionStatus);
			Assert.Equal(DateTime.MinValue, dto.TransactionTime);
			Assert.Equal(DateTimeKind.Unspecified, dto.TransactionTime.Kind);
		}

		// UT-SV-DTOOPENACCOUNTWITHINITIALDEPOSIT-004
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Arrange
			var openDateA = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc);
			var transactionTimeA = new DateTime(2026, 12, 11, 10, 15, 30, DateTimeKind.Utc);

			var openDateB = new DateTime(2026, 12, 20, 9, 15, 30, DateTimeKind.Utc);
			var transactionTimeB = new DateTime(2026, 12, 21, 10, 15, 30, DateTimeKind.Utc);

			// Act
			var s1 = OpenAccountWithInitialDepositResultDto.SuccessDto(
				4000000001L,
				AccountType.Savings,
				1250.25m,
				CurrencyCode.JPY,
				AccountStatus.Active,
				openDateA,
				7000000001L,
				1250.25m,
				TransactionStatus.Completed,
				transactionTimeA);
			var f1 = OpenAccountWithInitialDepositResultDto.Failure((int)AccountErrorCode.InvalidInitialDepositAmount, "The initial deposit amount must be greater than zero.");
			var s2 = OpenAccountWithInitialDepositResultDto.SuccessDto(
				4000000002L,
				AccountType.ForeignCurrency,
				3750.75m,
				CurrencyCode.USD,
				AccountStatus.Frozen,
				openDateB,
				7000000002L,
				2500.50m,
				TransactionStatus.Failed,
				transactionTimeB);
			var f2 = OpenAccountWithInitialDepositResultDto.Failure((int)AccountErrorCode.UnableToOperateDb, "A database error occurred during the operation.");

			// Assert
			Assert.NotSame(s1, f1);
			Assert.NotSame(s1, s2);
			Assert.NotSame(s1, f2);
			Assert.NotSame(f1, s2);
			Assert.NotSame(f1, f2);
			Assert.NotSame(s2, f2);
			Assert.IsType<OpenAccountWithInitialDepositResultDto>(s1);
			Assert.True(s1.Success);
			Assert.Equal(0, s1.Code);
			Assert.Null(s1.Message);
			Assert.Equal(4000000001L, s1.AccountId);
			Assert.Equal(AccountType.Savings, s1.AccountType);
			Assert.Equal(1250.25m, s1.Balance);
			Assert.Equal(CurrencyCode.JPY, s1.Currency);
			Assert.Equal(AccountStatus.Active, s1.Status);
			Assert.Equal(openDateA, s1.OpenDate);
			Assert.Equal(DateTimeKind.Utc, s1.OpenDate.Kind);
			Assert.Equal(7000000001L, s1.InitialDepositTransactionId);
			Assert.Equal(1250.25m, s1.InitialDepositAmount);
			Assert.Equal(TransactionStatus.Completed, s1.TransactionStatus);
			Assert.Equal(transactionTimeA, s1.TransactionTime);
			Assert.Equal(DateTimeKind.Utc, s1.TransactionTime.Kind);
			Assert.IsType<OpenAccountWithInitialDepositResultDto>(f1);
			Assert.False(f1.Success);
			Assert.Equal(2100, f1.Code);
			Assert.Equal("The initial deposit amount must be greater than zero.", f1.Message);
			Assert.Equal(0L, f1.AccountId);
			Assert.Equal((AccountType)0, f1.AccountType);
			Assert.Equal(0m, f1.Balance);
			Assert.Equal(CurrencyCode.JPY, f1.Currency);
			Assert.Equal((AccountStatus)0, f1.Status);
			Assert.Equal(DateTime.MinValue, f1.OpenDate);
			Assert.Equal(DateTimeKind.Unspecified, f1.OpenDate.Kind);
			Assert.Equal(0L, f1.InitialDepositTransactionId);
			Assert.Equal(0m, f1.InitialDepositAmount);
			Assert.Equal(TransactionStatus.Pending, f1.TransactionStatus);
			Assert.Equal(DateTime.MinValue, f1.TransactionTime);
			Assert.Equal(DateTimeKind.Unspecified, f1.TransactionTime.Kind);
			Assert.IsType<OpenAccountWithInitialDepositResultDto>(s2);
			Assert.True(s2.Success);
			Assert.Equal(0, s2.Code);
			Assert.Null(s2.Message);
			Assert.Equal(4000000002L, s2.AccountId);
			Assert.Equal(AccountType.ForeignCurrency, s2.AccountType);
			Assert.Equal(3750.75m, s2.Balance);
			Assert.Equal(CurrencyCode.USD, s2.Currency);
			Assert.Equal(AccountStatus.Frozen, s2.Status);
			Assert.Equal(openDateB, s2.OpenDate);
			Assert.Equal(DateTimeKind.Utc, s2.OpenDate.Kind);
			Assert.Equal(7000000002L, s2.InitialDepositTransactionId);
			Assert.Equal(2500.50m, s2.InitialDepositAmount);
			Assert.Equal(TransactionStatus.Failed, s2.TransactionStatus);
			Assert.Equal(transactionTimeB, s2.TransactionTime);
			Assert.Equal(DateTimeKind.Utc, s2.TransactionTime.Kind);
			Assert.IsType<OpenAccountWithInitialDepositResultDto>(f2);
			Assert.False(f2.Success);
			Assert.Equal(2999, f2.Code);
			Assert.Equal("A database error occurred during the operation.", f2.Message);
			Assert.Equal(0L, f2.AccountId);
			Assert.Equal((AccountType)0, f2.AccountType);
			Assert.Equal(0m, f2.Balance);
			Assert.Equal(CurrencyCode.JPY, f2.Currency);
			Assert.Equal((AccountStatus)0, f2.Status);
			Assert.Equal(DateTime.MinValue, f2.OpenDate);
			Assert.Equal(DateTimeKind.Unspecified, f2.OpenDate.Kind);
			Assert.Equal(0L, f2.InitialDepositTransactionId);
			Assert.Equal(0m, f2.InitialDepositAmount);
			Assert.Equal(TransactionStatus.Pending, f2.TransactionStatus);
			Assert.Equal(DateTime.MinValue, f2.TransactionTime);
			Assert.Equal(DateTimeKind.Unspecified, f2.TransactionTime.Kind);
		}
	}
}