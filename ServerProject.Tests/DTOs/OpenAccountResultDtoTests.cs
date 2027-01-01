using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class OpenAccountResultDtoTests
	{
		// UT-SV-DTOOPENACCOUNT-001
		[Fact]
		public void SuccessDto_ValidAccountData_ReturnsSuccessState()
		{
			// Arrange
			var openDateA = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc);

			// Act
			var dto = OpenAccountResultDto.SuccessDto(
				4000000001L,
				AccountType.Savings,
				0m,
				CurrencyCode.JPY,
				AccountStatus.Active,
				openDateA);

			// Assert
			Assert.IsType<OpenAccountResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.Equal(4000000001L, dto.AccountId);
			Assert.Equal(AccountType.Savings, dto.AccountType);
			Assert.Equal(0m, dto.Balance);
			Assert.Equal(CurrencyCode.JPY, dto.Currency);
			Assert.Equal(AccountStatus.Active, dto.Status);
			Assert.Equal(openDateA, dto.OpenDate);
			Assert.Equal(DateTimeKind.Utc, dto.OpenDate.Kind);
		}

		// UT-SV-DTOOPENACCOUNT-002
		[Fact]
		public void Failure_AccountAlreadyExists_ReturnsFailureState()
		{
			// Act
			var dto = OpenAccountResultDto.Failure((int)AccountErrorCode.AccountAlreadyExists, "The customer already has an available account with the same currency.");

			// Assert
			Assert.IsType<OpenAccountResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(2003, dto.Code);
			Assert.Equal("The customer already has an available account with the same currency.", dto.Message);
			Assert.Equal(0L, dto.AccountId);
			Assert.Equal((AccountType)0, dto.AccountType);
			Assert.Equal(0m, dto.Balance);
			Assert.Equal(CurrencyCode.JPY, dto.Currency);
			Assert.Equal((AccountStatus)0, dto.Status);
			Assert.Equal(DateTime.MinValue, dto.OpenDate);
			Assert.Equal(DateTimeKind.Unspecified, dto.OpenDate.Kind);
		}

		// UT-SV-DTOOPENACCOUNT-003
		[Fact]
		public void Failure_UnableToOperateDb_ReturnsFailureState()
		{
			// Act
			var dto = OpenAccountResultDto.Failure((int)AccountErrorCode.UnableToOperateDb, "A database error occurred during the operation.");

			// Assert
			Assert.IsType<OpenAccountResultDto>(dto);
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
		}

		// UT-SV-DTOOPENACCOUNT-004
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Arrange
			var openDateA = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc);

			var openDateB = new DateTime(2026, 12, 20, 9, 15, 30, DateTimeKind.Utc);

			// Act
			var s1 = OpenAccountResultDto.SuccessDto(
				4000000001L,
				AccountType.Savings,
				0m,
				CurrencyCode.JPY,
				AccountStatus.Active,
				openDateA);
			var f1 = OpenAccountResultDto.Failure((int)AccountErrorCode.AccountAlreadyExists, "The customer already has an available account with the same currency.");
			var s2 = OpenAccountResultDto.SuccessDto(
				4000000002L,
				AccountType.ForeignCurrency,
				3750.75m,
				CurrencyCode.USD,
				AccountStatus.Frozen,
				openDateB);
			var f2 = OpenAccountResultDto.Failure((int)AccountErrorCode.UnableToOperateDb, "A database error occurred during the operation.");

			// Assert
			Assert.NotSame(s1, f1);
			Assert.NotSame(s1, s2);
			Assert.NotSame(s1, f2);
			Assert.NotSame(f1, s2);
			Assert.NotSame(f1, f2);
			Assert.NotSame(s2, f2);
			Assert.IsType<OpenAccountResultDto>(s1);
			Assert.True(s1.Success);
			Assert.Equal(0, s1.Code);
			Assert.Null(s1.Message);
			Assert.Equal(4000000001L, s1.AccountId);
			Assert.Equal(AccountType.Savings, s1.AccountType);
			Assert.Equal(0m, s1.Balance);
			Assert.Equal(CurrencyCode.JPY, s1.Currency);
			Assert.Equal(AccountStatus.Active, s1.Status);
			Assert.Equal(openDateA, s1.OpenDate);
			Assert.Equal(DateTimeKind.Utc, s1.OpenDate.Kind);
			Assert.IsType<OpenAccountResultDto>(f1);
			Assert.False(f1.Success);
			Assert.Equal(2003, f1.Code);
			Assert.Equal("The customer already has an available account with the same currency.", f1.Message);
			Assert.Equal(0L, f1.AccountId);
			Assert.Equal((AccountType)0, f1.AccountType);
			Assert.Equal(0m, f1.Balance);
			Assert.Equal(CurrencyCode.JPY, f1.Currency);
			Assert.Equal((AccountStatus)0, f1.Status);
			Assert.Equal(DateTime.MinValue, f1.OpenDate);
			Assert.Equal(DateTimeKind.Unspecified, f1.OpenDate.Kind);
			Assert.IsType<OpenAccountResultDto>(s2);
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
			Assert.IsType<OpenAccountResultDto>(f2);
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
		}
	}
}