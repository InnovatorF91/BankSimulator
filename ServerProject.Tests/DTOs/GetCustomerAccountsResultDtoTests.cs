using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class GetCustomerAccountsResultDtoTests
	{
		// UT-SV-DTOGETCUSTOMERACCOUNTS-001
		[Fact]
		public void SuccessDto_MultipleItems_ReturnsSameListInOrder()
		{
			// Arrange
			var itemA = new AccountDto
			{
				AccountId = 4000000001L,
				AccountType = AccountType.Savings,
				Balance = 125000m,
				Currency = CurrencyCode.JPY,
				Status = AccountStatus.Active,
				OpenDate = new DateTime(2026, 1, 10, 8, 0, 0, DateTimeKind.Utc),
				CloseDate = null,
				UpdateDate = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc)
			};

			var itemB = new AccountDto
			{
				AccountId = 4000000002L,
				AccountType = AccountType.ForeignCurrency,
				Balance = 0m,
				Currency = CurrencyCode.USD,
				Status = AccountStatus.Closed,
				OpenDate = new DateTime(2026, 2, 20, 8, 30, 0, DateTimeKind.Utc),
				CloseDate = new DateTime(2026, 12, 19, 11, 0, 0, DateTimeKind.Utc),
				UpdateDate = new DateTime(2026, 12, 20, 10, 30, 45, DateTimeKind.Utc)
			};

			var items = new List<AccountDto> { itemA, itemB };

			// Act
			var dto = GetCustomerAccountsResultDto.SuccessDto(101, items);

			// Assert
			Assert.IsType<GetCustomerAccountsResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.Equal(101, dto.CustomerId);
			Assert.Same(items, dto.Accounts);
			Assert.Collection(dto.Accounts, element => Assert.Same(itemA, element), element => Assert.Same(itemB, element));
			Assert.Equal(4000000001L, dto.Accounts[0].AccountId);
			Assert.Equal(AccountType.Savings, dto.Accounts[0].AccountType);
			Assert.Equal(125000m, dto.Accounts[0].Balance);
			Assert.Equal(CurrencyCode.JPY, dto.Accounts[0].Currency);
			Assert.Equal(AccountStatus.Active, dto.Accounts[0].Status);
			Assert.Equal(new DateTime(2026, 1, 10, 8, 0, 0, DateTimeKind.Utc), dto.Accounts[0].OpenDate);
			Assert.Equal(DateTimeKind.Utc, dto.Accounts[0].OpenDate.Kind);
			Assert.Null(dto.Accounts[0].CloseDate);
			Assert.Equal(new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc), dto.Accounts[0].UpdateDate);
			Assert.Equal(DateTimeKind.Utc, dto.Accounts[0].UpdateDate.Kind);
			Assert.Equal(4000000002L, dto.Accounts[1].AccountId);
			Assert.Equal(AccountType.ForeignCurrency, dto.Accounts[1].AccountType);
			Assert.Equal(0m, dto.Accounts[1].Balance);
			Assert.Equal(CurrencyCode.USD, dto.Accounts[1].Currency);
			Assert.Equal(AccountStatus.Closed, dto.Accounts[1].Status);
			Assert.Equal(new DateTime(2026, 2, 20, 8, 30, 0, DateTimeKind.Utc), dto.Accounts[1].OpenDate);
			Assert.Equal(DateTimeKind.Utc, dto.Accounts[1].OpenDate.Kind);
			Assert.True(dto.Accounts[1].CloseDate.HasValue);
			Assert.Equal<DateTime?>(new DateTime(2026, 12, 19, 11, 0, 0, DateTimeKind.Utc), dto.Accounts[1].CloseDate);
			Assert.Equal(DateTimeKind.Utc, dto.Accounts[1].CloseDate.GetValueOrDefault().Kind);
			Assert.Equal(new DateTime(2026, 12, 20, 10, 30, 45, DateTimeKind.Utc), dto.Accounts[1].UpdateDate);
			Assert.Equal(DateTimeKind.Utc, dto.Accounts[1].UpdateDate.Kind);
		}

		// UT-SV-DTOGETCUSTOMERACCOUNTS-002
		[Fact]
		public void SuccessDto_EmptyList_ReturnsSuccessState()
		{
			// Arrange
			var items = new List<AccountDto>();

			// Act
			var dto = GetCustomerAccountsResultDto.SuccessDto(101, items);

			// Assert
			Assert.IsType<GetCustomerAccountsResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.Equal(101, dto.CustomerId);
			Assert.Same(items, dto.Accounts);
			Assert.NotNull(dto.Accounts);
			Assert.Empty(dto.Accounts);
		}

		// UT-SV-DTOGETCUSTOMERACCOUNTS-003
		[Fact]
		public void Failure_CustomerNotFound_ReturnsFailureState()
		{
			// Act
			var dto = GetCustomerAccountsResultDto.Failure((int)CustomerErrorCode.CustomerNotFound, "The customer does not exist.");

			// Assert
			Assert.IsType<GetCustomerAccountsResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1001, dto.Code);
			Assert.Equal("The customer does not exist.", dto.Message);
			Assert.Equal(0, dto.CustomerId);
			Assert.NotNull(dto.Accounts);
			Assert.Empty(dto.Accounts);
		}

		// UT-SV-DTOGETCUSTOMERACCOUNTS-004
		[Fact]
		public void Failure_UnableToOperateDb_ReturnsFailureState()
		{
			// Act
			var dto = GetCustomerAccountsResultDto.Failure((int)AccountErrorCode.UnableToOperateDb, "A database error occurred during the operation.");

			// Assert
			Assert.IsType<GetCustomerAccountsResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(2999, dto.Code);
			Assert.Equal("A database error occurred during the operation.", dto.Message);
			Assert.Equal(0, dto.CustomerId);
			Assert.NotNull(dto.Accounts);
			Assert.Empty(dto.Accounts);
		}

		// UT-SV-DTOGETCUSTOMERACCOUNTS-005
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Arrange
			var itemA = new AccountDto
			{
				AccountId = 4000000001L,
				AccountType = AccountType.Savings,
				Balance = 125000m,
				Currency = CurrencyCode.JPY,
				Status = AccountStatus.Active,
				OpenDate = new DateTime(2026, 1, 10, 8, 0, 0, DateTimeKind.Utc),
				CloseDate = null,
				UpdateDate = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc)
			};

			var itemB = new AccountDto
			{
				AccountId = 4000000002L,
				AccountType = AccountType.ForeignCurrency,
				Balance = 0m,
				Currency = CurrencyCode.USD,
				Status = AccountStatus.Closed,
				OpenDate = new DateTime(2026, 2, 20, 8, 30, 0, DateTimeKind.Utc),
				CloseDate = new DateTime(2026, 12, 19, 11, 0, 0, DateTimeKind.Utc),
				UpdateDate = new DateTime(2026, 12, 20, 10, 30, 45, DateTimeKind.Utc)
			};

			var itemsA = new List<AccountDto> { itemA };
			var itemsB = new List<AccountDto> { itemB };

			// Act
			var s1 = GetCustomerAccountsResultDto.SuccessDto(101, itemsA);
			var f1 = GetCustomerAccountsResultDto.Failure((int)CustomerErrorCode.CustomerNotFound, "The customer does not exist.");
			var s2 = GetCustomerAccountsResultDto.SuccessDto(202, itemsB);
			var f2 = GetCustomerAccountsResultDto.Failure((int)AccountErrorCode.UnableToOperateDb, "A database error occurred during the operation.");

			// Assert
			Assert.NotSame(s1, f1);
			Assert.NotSame(s1, s2);
			Assert.NotSame(s1, f2);
			Assert.NotSame(f1, s2);
			Assert.NotSame(f1, f2);
			Assert.NotSame(s2, f2);
			Assert.NotSame(s1.Accounts, f1.Accounts);
			Assert.NotSame(s1.Accounts, s2.Accounts);
			Assert.NotSame(s1.Accounts, f2.Accounts);
			Assert.NotSame(f1.Accounts, s2.Accounts);
			Assert.NotSame(f1.Accounts, f2.Accounts);
			Assert.NotSame(s2.Accounts, f2.Accounts);
			Assert.IsType<GetCustomerAccountsResultDto>(s1);
			Assert.True(s1.Success);
			Assert.Equal(0, s1.Code);
			Assert.Null(s1.Message);
			Assert.Equal(101, s1.CustomerId);
			Assert.Same(itemsA, s1.Accounts);
			Assert.Same(itemA, Assert.Single(s1.Accounts));
			Assert.Equal(4000000001L, s1.Accounts[0].AccountId);
			Assert.Equal(AccountType.Savings, s1.Accounts[0].AccountType);
			Assert.Equal(125000m, s1.Accounts[0].Balance);
			Assert.Equal(CurrencyCode.JPY, s1.Accounts[0].Currency);
			Assert.Equal(AccountStatus.Active, s1.Accounts[0].Status);
			Assert.Equal(new DateTime(2026, 1, 10, 8, 0, 0, DateTimeKind.Utc), s1.Accounts[0].OpenDate);
			Assert.Equal(DateTimeKind.Utc, s1.Accounts[0].OpenDate.Kind);
			Assert.Null(s1.Accounts[0].CloseDate);
			Assert.Equal(new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc), s1.Accounts[0].UpdateDate);
			Assert.Equal(DateTimeKind.Utc, s1.Accounts[0].UpdateDate.Kind);
			Assert.IsType<GetCustomerAccountsResultDto>(f1);
			Assert.False(f1.Success);
			Assert.Equal(1001, f1.Code);
			Assert.Equal("The customer does not exist.", f1.Message);
			Assert.Equal(0, f1.CustomerId);
			Assert.NotNull(f1.Accounts);
			Assert.Empty(f1.Accounts);
			Assert.IsType<GetCustomerAccountsResultDto>(s2);
			Assert.True(s2.Success);
			Assert.Equal(0, s2.Code);
			Assert.Null(s2.Message);
			Assert.Equal(202, s2.CustomerId);
			Assert.Same(itemsB, s2.Accounts);
			Assert.Same(itemB, Assert.Single(s2.Accounts));
			Assert.Equal(4000000002L, s2.Accounts[0].AccountId);
			Assert.Equal(AccountType.ForeignCurrency, s2.Accounts[0].AccountType);
			Assert.Equal(0m, s2.Accounts[0].Balance);
			Assert.Equal(CurrencyCode.USD, s2.Accounts[0].Currency);
			Assert.Equal(AccountStatus.Closed, s2.Accounts[0].Status);
			Assert.Equal(new DateTime(2026, 2, 20, 8, 30, 0, DateTimeKind.Utc), s2.Accounts[0].OpenDate);
			Assert.Equal(DateTimeKind.Utc, s2.Accounts[0].OpenDate.Kind);
			Assert.True(s2.Accounts[0].CloseDate.HasValue);
			Assert.Equal<DateTime?>(new DateTime(2026, 12, 19, 11, 0, 0, DateTimeKind.Utc), s2.Accounts[0].CloseDate);
			Assert.Equal(DateTimeKind.Utc, s2.Accounts[0].CloseDate.GetValueOrDefault().Kind);
			Assert.Equal(new DateTime(2026, 12, 20, 10, 30, 45, DateTimeKind.Utc), s2.Accounts[0].UpdateDate);
			Assert.Equal(DateTimeKind.Utc, s2.Accounts[0].UpdateDate.Kind);
			Assert.IsType<GetCustomerAccountsResultDto>(f2);
			Assert.False(f2.Success);
			Assert.Equal(2999, f2.Code);
			Assert.Equal("A database error occurred during the operation.", f2.Message);
			Assert.Equal(0, f2.CustomerId);
			Assert.NotNull(f2.Accounts);
			Assert.Empty(f2.Accounts);
		}
	}
}