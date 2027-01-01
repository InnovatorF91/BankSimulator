using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class GetAccountOperationLogsResultDtoTests
	{
		// UT-SV-DTOGETACCOUNTOPERATIONLOGS-001
		[Fact]
		public void SuccessDto_MultipleItems_ReturnsSameListInOrder()
		{
			// Arrange
			var itemA = new AccountOperationLogDto
			{
				OperationLogId = 8000000001L,
				AccountId = 4000000001L,
				CustomerId = 101,
				OperationType = AccountOperationType.Freeze,
				OldStatus = AccountStatus.Active,
				NewStatus = AccountStatus.Frozen,
				Reason = "Administrative review",
				OperatedBy = 301,
				OperatedAt = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc)
			};

			var itemB = new AccountOperationLogDto
			{
				OperationLogId = 8000000002L,
				AccountId = 4000000001L,
				CustomerId = 101,
				OperationType = AccountOperationType.Close,
				OldStatus = AccountStatus.Frozen,
				NewStatus = AccountStatus.Closed,
				Reason = null,
				OperatedBy = null,
				OperatedAt = new DateTime(2026, 12, 20, 10, 15, 30, DateTimeKind.Utc)
			};

			var items = new List<AccountOperationLogDto> { itemA, itemB };

			// Act
			var dto = GetAccountOperationLogsResultDto.SuccessDto(4000000001L, items);

			// Assert
			Assert.IsType<GetAccountOperationLogsResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.Equal(4000000001L, dto.AccountId);
			Assert.Same(items, dto.Logs);
			Assert.Collection(dto.Logs, element => Assert.Same(itemA, element), element => Assert.Same(itemB, element));
			Assert.Equal(8000000001L, dto.Logs[0].OperationLogId);
			Assert.Equal(4000000001L, dto.Logs[0].AccountId);
			Assert.Equal(101, dto.Logs[0].CustomerId);
			Assert.Equal(AccountOperationType.Freeze, dto.Logs[0].OperationType);
			Assert.Equal<AccountStatus?>(AccountStatus.Active, dto.Logs[0].OldStatus);
			Assert.Equal<AccountStatus?>(AccountStatus.Frozen, dto.Logs[0].NewStatus);
			Assert.Equal("Administrative review", dto.Logs[0].Reason);
			Assert.Equal<int?>(301, dto.Logs[0].OperatedBy);
			Assert.Equal(new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc), dto.Logs[0].OperatedAt);
			Assert.Equal(DateTimeKind.Utc, dto.Logs[0].OperatedAt.Kind);
			Assert.Equal(8000000002L, dto.Logs[1].OperationLogId);
			Assert.Equal(4000000001L, dto.Logs[1].AccountId);
			Assert.Equal(101, dto.Logs[1].CustomerId);
			Assert.Equal(AccountOperationType.Close, dto.Logs[1].OperationType);
			Assert.Equal<AccountStatus?>(AccountStatus.Frozen, dto.Logs[1].OldStatus);
			Assert.Equal<AccountStatus?>(AccountStatus.Closed, dto.Logs[1].NewStatus);
			Assert.Null(dto.Logs[1].Reason);
			Assert.Null(dto.Logs[1].OperatedBy);
			Assert.Equal(new DateTime(2026, 12, 20, 10, 15, 30, DateTimeKind.Utc), dto.Logs[1].OperatedAt);
			Assert.Equal(DateTimeKind.Utc, dto.Logs[1].OperatedAt.Kind);
		}

		// UT-SV-DTOGETACCOUNTOPERATIONLOGS-002
		[Fact]
		public void SuccessDto_EmptyList_ReturnsSuccessState()
		{
			// Arrange
			var items = new List<AccountOperationLogDto>();

			// Act
			var dto = GetAccountOperationLogsResultDto.SuccessDto(4000000001L, items);

			// Assert
			Assert.IsType<GetAccountOperationLogsResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.Equal(4000000001L, dto.AccountId);
			Assert.Same(items, dto.Logs);
			Assert.NotNull(dto.Logs);
			Assert.Empty(dto.Logs);
		}

		// UT-SV-DTOGETACCOUNTOPERATIONLOGS-003
		[Fact]
		public void Failure_AccountNotFound_ReturnsFailureState()
		{
			// Act
			var dto = GetAccountOperationLogsResultDto.Failure((int)AccountErrorCode.AccountNotFound, "The account does not exist.");

			// Assert
			Assert.IsType<GetAccountOperationLogsResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(2001, dto.Code);
			Assert.Equal("The account does not exist.", dto.Message);
			Assert.Equal(0L, dto.AccountId);
			Assert.NotNull(dto.Logs);
			Assert.Empty(dto.Logs);
		}

		// UT-SV-DTOGETACCOUNTOPERATIONLOGS-004
		[Fact]
		public void Failure_UnableToOperateDb_ReturnsFailureState()
		{
			// Act
			var dto = GetAccountOperationLogsResultDto.Failure((int)AccountErrorCode.UnableToOperateDb, "A database error occurred during the operation.");

			// Assert
			Assert.IsType<GetAccountOperationLogsResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(2999, dto.Code);
			Assert.Equal("A database error occurred during the operation.", dto.Message);
			Assert.Equal(0L, dto.AccountId);
			Assert.NotNull(dto.Logs);
			Assert.Empty(dto.Logs);
		}

		// UT-SV-DTOGETACCOUNTOPERATIONLOGS-005
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Arrange
			var itemA = new AccountOperationLogDto
			{
				OperationLogId = 8000000001L,
				AccountId = 4000000001L,
				CustomerId = 101,
				OperationType = AccountOperationType.Freeze,
				OldStatus = AccountStatus.Active,
				NewStatus = AccountStatus.Frozen,
				Reason = "Administrative review",
				OperatedBy = 301,
				OperatedAt = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc)
			};

			var itemB = new AccountOperationLogDto
			{
				OperationLogId = 8000000002L,
				AccountId = 4000000002L,
				CustomerId = 202,
				OperationType = AccountOperationType.Close,
				OldStatus = AccountStatus.Frozen,
				NewStatus = AccountStatus.Closed,
				Reason = null,
				OperatedBy = null,
				OperatedAt = new DateTime(2026, 12, 20, 10, 15, 30, DateTimeKind.Utc)
			};

			var itemsA = new List<AccountOperationLogDto> { itemA };
			var itemsB = new List<AccountOperationLogDto> { itemB };

			// Act
			var s1 = GetAccountOperationLogsResultDto.SuccessDto(4000000001L, itemsA);
			var f1 = GetAccountOperationLogsResultDto.Failure((int)AccountErrorCode.AccountNotFound, "The account does not exist.");
			var s2 = GetAccountOperationLogsResultDto.SuccessDto(4000000002L, itemsB);
			var f2 = GetAccountOperationLogsResultDto.Failure((int)AccountErrorCode.UnableToOperateDb, "A database error occurred during the operation.");

			// Assert
			Assert.NotSame(s1, f1);
			Assert.NotSame(s1, s2);
			Assert.NotSame(s1, f2);
			Assert.NotSame(f1, s2);
			Assert.NotSame(f1, f2);
			Assert.NotSame(s2, f2);
			Assert.NotSame(s1.Logs, f1.Logs);
			Assert.NotSame(s1.Logs, s2.Logs);
			Assert.NotSame(s1.Logs, f2.Logs);
			Assert.NotSame(f1.Logs, s2.Logs);
			Assert.NotSame(f1.Logs, f2.Logs);
			Assert.NotSame(s2.Logs, f2.Logs);
			Assert.IsType<GetAccountOperationLogsResultDto>(s1);
			Assert.True(s1.Success);
			Assert.Equal(0, s1.Code);
			Assert.Null(s1.Message);
			Assert.Equal(4000000001L, s1.AccountId);
			Assert.Same(itemsA, s1.Logs);
			Assert.Same(itemA, Assert.Single(s1.Logs));
			Assert.Equal(8000000001L, s1.Logs[0].OperationLogId);
			Assert.Equal(4000000001L, s1.Logs[0].AccountId);
			Assert.Equal(101, s1.Logs[0].CustomerId);
			Assert.Equal(AccountOperationType.Freeze, s1.Logs[0].OperationType);
			Assert.Equal<AccountStatus?>(AccountStatus.Active, s1.Logs[0].OldStatus);
			Assert.Equal<AccountStatus?>(AccountStatus.Frozen, s1.Logs[0].NewStatus);
			Assert.Equal("Administrative review", s1.Logs[0].Reason);
			Assert.Equal<int?>(301, s1.Logs[0].OperatedBy);
			Assert.Equal(new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc), s1.Logs[0].OperatedAt);
			Assert.Equal(DateTimeKind.Utc, s1.Logs[0].OperatedAt.Kind);
			Assert.IsType<GetAccountOperationLogsResultDto>(f1);
			Assert.False(f1.Success);
			Assert.Equal(2001, f1.Code);
			Assert.Equal("The account does not exist.", f1.Message);
			Assert.Equal(0L, f1.AccountId);
			Assert.NotNull(f1.Logs);
			Assert.Empty(f1.Logs);
			Assert.IsType<GetAccountOperationLogsResultDto>(s2);
			Assert.True(s2.Success);
			Assert.Equal(0, s2.Code);
			Assert.Null(s2.Message);
			Assert.Equal(4000000002L, s2.AccountId);
			Assert.Same(itemsB, s2.Logs);
			Assert.Same(itemB, Assert.Single(s2.Logs));
			Assert.Equal(8000000002L, s2.Logs[0].OperationLogId);
			Assert.Equal(4000000002L, s2.Logs[0].AccountId);
			Assert.Equal(202, s2.Logs[0].CustomerId);
			Assert.Equal(AccountOperationType.Close, s2.Logs[0].OperationType);
			Assert.Equal<AccountStatus?>(AccountStatus.Frozen, s2.Logs[0].OldStatus);
			Assert.Equal<AccountStatus?>(AccountStatus.Closed, s2.Logs[0].NewStatus);
			Assert.Null(s2.Logs[0].Reason);
			Assert.Null(s2.Logs[0].OperatedBy);
			Assert.Equal(new DateTime(2026, 12, 20, 10, 15, 30, DateTimeKind.Utc), s2.Logs[0].OperatedAt);
			Assert.Equal(DateTimeKind.Utc, s2.Logs[0].OperatedAt.Kind);
			Assert.IsType<GetAccountOperationLogsResultDto>(f2);
			Assert.False(f2.Success);
			Assert.Equal(2999, f2.Code);
			Assert.Equal("A database error occurred during the operation.", f2.Message);
			Assert.Equal(0L, f2.AccountId);
			Assert.NotNull(f2.Logs);
			Assert.Empty(f2.Logs);
		}
	}
}