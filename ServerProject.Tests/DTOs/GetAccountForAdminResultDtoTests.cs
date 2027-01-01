using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class GetAccountForAdminResultDtoTests
	{
		// UT-SV-DTOGETACCOUNTFORADMIN-001
		[Fact]
		public void SuccessDto_OpenAccount_ReturnsSuccessState()
		{
			// Arrange
			var openDateA = new DateTime(2026, 1, 10, 8, 0, 0, DateTimeKind.Utc);
			var updateDateA = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc);

			// Act
			var dto = GetAccountForAdminResultDto.SuccessDto(
				4000000001L,
				101,
				AccountType.Savings,
				125000m,
				CurrencyCode.JPY,
				AccountStatus.Active,
				openDateA,
				null,
				updateDateA);

			// Assert
			Assert.IsType<GetAccountForAdminResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.Equal(4000000001L, dto.AccountId);
			Assert.Equal(101, dto.CustomerId);
			Assert.Equal(AccountType.Savings, dto.AccountType);
			Assert.Equal(125000m, dto.Balance);
			Assert.Equal(CurrencyCode.JPY, dto.Currency);
			Assert.Equal(AccountStatus.Active, dto.Status);
			Assert.Equal(openDateA, dto.OpenDate);
			Assert.Equal(DateTimeKind.Utc, dto.OpenDate.Kind);
			Assert.Null(dto.CloseDate);
			Assert.Equal(updateDateA, dto.UpdateDate);
			Assert.Equal(DateTimeKind.Utc, dto.UpdateDate.Kind);
		}

		// UT-SV-DTOGETACCOUNTFORADMIN-002
		[Fact]
		public void SuccessDto_ClosedAccount_ReturnsSuccessState()
		{
			// Arrange
			var openDateB = new DateTime(2026, 2, 20, 8, 30, 0, DateTimeKind.Utc);
			var closeDateB = new DateTime(2026, 12, 19, 11, 0, 0, DateTimeKind.Utc);
			var updateDateB = new DateTime(2026, 12, 20, 10, 30, 45, DateTimeKind.Utc);

			// Act
			var dto = GetAccountForAdminResultDto.SuccessDto(
				4000000002L,
				202,
				AccountType.ForeignCurrency,
				0m,
				CurrencyCode.USD,
				AccountStatus.Closed,
				openDateB,
				closeDateB,
				updateDateB);

			// Assert
			Assert.IsType<GetAccountForAdminResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.Equal(4000000002L, dto.AccountId);
			Assert.Equal(202, dto.CustomerId);
			Assert.Equal(AccountType.ForeignCurrency, dto.AccountType);
			Assert.Equal(0m, dto.Balance);
			Assert.Equal(CurrencyCode.USD, dto.Currency);
			Assert.Equal(AccountStatus.Closed, dto.Status);
			Assert.Equal(openDateB, dto.OpenDate);
			Assert.Equal(DateTimeKind.Utc, dto.OpenDate.Kind);
			Assert.True(dto.CloseDate.HasValue);
			Assert.Equal<DateTime?>(closeDateB, dto.CloseDate);
			Assert.Equal(DateTimeKind.Utc, dto.CloseDate.GetValueOrDefault().Kind);
			Assert.Equal(updateDateB, dto.UpdateDate);
			Assert.Equal(DateTimeKind.Utc, dto.UpdateDate.Kind);
		}

		// UT-SV-DTOGETACCOUNTFORADMIN-003
		[Fact]
		public void Failure_AccountNotFound_ReturnsFailureState()
		{
			// Act
			var dto = GetAccountForAdminResultDto.Failure((int)AccountErrorCode.AccountNotFound, "The account does not exist.");

			// Assert
			Assert.IsType<GetAccountForAdminResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(2001, dto.Code);
			Assert.Equal("The account does not exist.", dto.Message);
			Assert.Equal(0L, dto.AccountId);
			Assert.Equal(0, dto.CustomerId);
			Assert.Equal((AccountType)0, dto.AccountType);
			Assert.Equal(0m, dto.Balance);
			Assert.Equal(CurrencyCode.JPY, dto.Currency);
			Assert.Equal((AccountStatus)0, dto.Status);
			Assert.Equal(DateTime.MinValue, dto.OpenDate);
			Assert.Equal(DateTimeKind.Unspecified, dto.OpenDate.Kind);
			Assert.Null(dto.CloseDate);
			Assert.Equal(DateTime.MinValue, dto.UpdateDate);
			Assert.Equal(DateTimeKind.Unspecified, dto.UpdateDate.Kind);
		}

		// UT-SV-DTOGETACCOUNTFORADMIN-004
		[Fact]
		public void Failure_UnableToOperateDb_ReturnsFailureState()
		{
			// Act
			var dto = GetAccountForAdminResultDto.Failure((int)AccountErrorCode.UnableToOperateDb, "A database error occurred during the operation.");

			// Assert
			Assert.IsType<GetAccountForAdminResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(2999, dto.Code);
			Assert.Equal("A database error occurred during the operation.", dto.Message);
			Assert.Equal(0L, dto.AccountId);
			Assert.Equal(0, dto.CustomerId);
			Assert.Equal((AccountType)0, dto.AccountType);
			Assert.Equal(0m, dto.Balance);
			Assert.Equal(CurrencyCode.JPY, dto.Currency);
			Assert.Equal((AccountStatus)0, dto.Status);
			Assert.Equal(DateTime.MinValue, dto.OpenDate);
			Assert.Equal(DateTimeKind.Unspecified, dto.OpenDate.Kind);
			Assert.Null(dto.CloseDate);
			Assert.Equal(DateTime.MinValue, dto.UpdateDate);
			Assert.Equal(DateTimeKind.Unspecified, dto.UpdateDate.Kind);
		}

		// UT-SV-DTOGETACCOUNTFORADMIN-005
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Arrange
			var openDateA = new DateTime(2026, 1, 10, 8, 0, 0, DateTimeKind.Utc);
			var updateDateA = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc);

			var openDateB = new DateTime(2026, 2, 20, 8, 30, 0, DateTimeKind.Utc);
			var closeDateB = new DateTime(2026, 12, 19, 11, 0, 0, DateTimeKind.Utc);
			var updateDateB = new DateTime(2026, 12, 20, 10, 30, 45, DateTimeKind.Utc);

			// Act
			var s1 = GetAccountForAdminResultDto.SuccessDto(
				4000000001L,
				101,
				AccountType.Savings,
				125000m,
				CurrencyCode.JPY,
				AccountStatus.Active,
				openDateA,
				null,
				updateDateA);
			var f1 = GetAccountForAdminResultDto.Failure((int)AccountErrorCode.AccountNotFound, "The account does not exist.");
			var s2 = GetAccountForAdminResultDto.SuccessDto(
				4000000002L,
				202,
				AccountType.ForeignCurrency,
				0m,
				CurrencyCode.USD,
				AccountStatus.Closed,
				openDateB,
				closeDateB,
				updateDateB);
			var f2 = GetAccountForAdminResultDto.Failure((int)AccountErrorCode.UnableToOperateDb, "A database error occurred during the operation.");

			// Assert
			Assert.NotSame(s1, f1);
			Assert.NotSame(s1, s2);
			Assert.NotSame(s1, f2);
			Assert.NotSame(f1, s2);
			Assert.NotSame(f1, f2);
			Assert.NotSame(s2, f2);
			Assert.IsType<GetAccountForAdminResultDto>(s1);
			Assert.True(s1.Success);
			Assert.Equal(0, s1.Code);
			Assert.Null(s1.Message);
			Assert.Equal(4000000001L, s1.AccountId);
			Assert.Equal(101, s1.CustomerId);
			Assert.Equal(AccountType.Savings, s1.AccountType);
			Assert.Equal(125000m, s1.Balance);
			Assert.Equal(CurrencyCode.JPY, s1.Currency);
			Assert.Equal(AccountStatus.Active, s1.Status);
			Assert.Equal(openDateA, s1.OpenDate);
			Assert.Equal(DateTimeKind.Utc, s1.OpenDate.Kind);
			Assert.Null(s1.CloseDate);
			Assert.Equal(updateDateA, s1.UpdateDate);
			Assert.Equal(DateTimeKind.Utc, s1.UpdateDate.Kind);
			Assert.IsType<GetAccountForAdminResultDto>(f1);
			Assert.False(f1.Success);
			Assert.Equal(2001, f1.Code);
			Assert.Equal("The account does not exist.", f1.Message);
			Assert.Equal(0L, f1.AccountId);
			Assert.Equal(0, f1.CustomerId);
			Assert.Equal((AccountType)0, f1.AccountType);
			Assert.Equal(0m, f1.Balance);
			Assert.Equal(CurrencyCode.JPY, f1.Currency);
			Assert.Equal((AccountStatus)0, f1.Status);
			Assert.Equal(DateTime.MinValue, f1.OpenDate);
			Assert.Equal(DateTimeKind.Unspecified, f1.OpenDate.Kind);
			Assert.Null(f1.CloseDate);
			Assert.Equal(DateTime.MinValue, f1.UpdateDate);
			Assert.Equal(DateTimeKind.Unspecified, f1.UpdateDate.Kind);
			Assert.IsType<GetAccountForAdminResultDto>(s2);
			Assert.True(s2.Success);
			Assert.Equal(0, s2.Code);
			Assert.Null(s2.Message);
			Assert.Equal(4000000002L, s2.AccountId);
			Assert.Equal(202, s2.CustomerId);
			Assert.Equal(AccountType.ForeignCurrency, s2.AccountType);
			Assert.Equal(0m, s2.Balance);
			Assert.Equal(CurrencyCode.USD, s2.Currency);
			Assert.Equal(AccountStatus.Closed, s2.Status);
			Assert.Equal(openDateB, s2.OpenDate);
			Assert.Equal(DateTimeKind.Utc, s2.OpenDate.Kind);
			Assert.True(s2.CloseDate.HasValue);
			Assert.Equal<DateTime?>(closeDateB, s2.CloseDate);
			Assert.Equal(DateTimeKind.Utc, s2.CloseDate.GetValueOrDefault().Kind);
			Assert.Equal(updateDateB, s2.UpdateDate);
			Assert.Equal(DateTimeKind.Utc, s2.UpdateDate.Kind);
			Assert.IsType<GetAccountForAdminResultDto>(f2);
			Assert.False(f2.Success);
			Assert.Equal(2999, f2.Code);
			Assert.Equal("A database error occurred during the operation.", f2.Message);
			Assert.Equal(0L, f2.AccountId);
			Assert.Equal(0, f2.CustomerId);
			Assert.Equal((AccountType)0, f2.AccountType);
			Assert.Equal(0m, f2.Balance);
			Assert.Equal(CurrencyCode.JPY, f2.Currency);
			Assert.Equal((AccountStatus)0, f2.Status);
			Assert.Equal(DateTime.MinValue, f2.OpenDate);
			Assert.Equal(DateTimeKind.Unspecified, f2.OpenDate.Kind);
			Assert.Null(f2.CloseDate);
			Assert.Equal(DateTime.MinValue, f2.UpdateDate);
			Assert.Equal(DateTimeKind.Unspecified, f2.UpdateDate.Kind);
		}
	}
}