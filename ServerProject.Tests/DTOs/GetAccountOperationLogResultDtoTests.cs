using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class GetAccountOperationLogResultDtoTests
	{
		// UT-SV-DTOGETACCOUNTOPERATIONLOG-001
		[Fact]
		public void SuccessDto_ValidLog_ReturnsSameLog()
		{
			// Arrange
			var operatedAtA = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc);
			var logA = new AccountOperationLogDto
			{
				OperationLogId = 8000000001L,
				AccountId = 4000000001L,
				CustomerId = 101,
				OperationType = AccountOperationType.Freeze,
				OldStatus = AccountStatus.Active,
				NewStatus = AccountStatus.Frozen,
				Reason = "Administrative review",
				OperatedBy = 301,
				OperatedAt = operatedAtA
			};

			// Act
			var dto = GetAccountOperationLogResultDto.SuccessDto(logA);

			// Assert
			Assert.IsType<GetAccountOperationLogResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.Same(logA, dto.Log);
			Assert.Equal(8000000001L, dto.Log!.OperationLogId);
			Assert.Equal(4000000001L, dto.Log!.AccountId);
			Assert.Equal(101, dto.Log!.CustomerId);
			Assert.Equal(AccountOperationType.Freeze, dto.Log!.OperationType);
			Assert.Equal<AccountStatus?>(AccountStatus.Active, dto.Log!.OldStatus);
			Assert.Equal<AccountStatus?>(AccountStatus.Frozen, dto.Log!.NewStatus);
			Assert.Equal("Administrative review", dto.Log!.Reason);
			Assert.Equal<int?>(301, dto.Log!.OperatedBy);
			Assert.Equal(operatedAtA, dto.Log!.OperatedAt);
			Assert.Equal(DateTimeKind.Utc, dto.Log!.OperatedAt.Kind);
		}

		// UT-SV-DTOGETACCOUNTOPERATIONLOG-002
		[Fact]
		public void Failure_AccountOperationLogNotFound_ReturnsFailureState()
		{
			// Act
			var dto = GetAccountOperationLogResultDto.Failure((int)AccountErrorCode.AccountOperationLogNotFound, "The account operation log does not exist.");

			// Assert
			Assert.IsType<GetAccountOperationLogResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(2010, dto.Code);
			Assert.Equal("The account operation log does not exist.", dto.Message);
			Assert.Null(dto.Log);
		}

		// UT-SV-DTOGETACCOUNTOPERATIONLOG-003
		[Fact]
		public void Failure_UnableToOperateDb_ReturnsFailureState()
		{
			// Act
			var dto = GetAccountOperationLogResultDto.Failure((int)AccountErrorCode.UnableToOperateDb, "A database error occurred during the operation.");

			// Assert
			Assert.IsType<GetAccountOperationLogResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(2999, dto.Code);
			Assert.Equal("A database error occurred during the operation.", dto.Message);
			Assert.Null(dto.Log);
		}

		// UT-SV-DTOGETACCOUNTOPERATIONLOG-004
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Arrange
			var operatedAtA = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc);
			var logA = new AccountOperationLogDto
			{
				OperationLogId = 8000000001L,
				AccountId = 4000000001L,
				CustomerId = 101,
				OperationType = AccountOperationType.Freeze,
				OldStatus = AccountStatus.Active,
				NewStatus = AccountStatus.Frozen,
				Reason = "Administrative review",
				OperatedBy = 301,
				OperatedAt = operatedAtA
			};

			var operatedAtB = new DateTime(2026, 12, 20, 10, 15, 30, DateTimeKind.Utc);
			var logB = new AccountOperationLogDto
			{
				OperationLogId = 8000000002L,
				AccountId = 4000000002L,
				CustomerId = 202,
				OperationType = AccountOperationType.Close,
				OldStatus = AccountStatus.Active,
				NewStatus = AccountStatus.Closed,
				Reason = null,
				OperatedBy = null,
				OperatedAt = operatedAtB
			};

			// Act
			var s1 = GetAccountOperationLogResultDto.SuccessDto(logA);
			var f1 = GetAccountOperationLogResultDto.Failure((int)AccountErrorCode.AccountOperationLogNotFound, "The account operation log does not exist.");
			var s2 = GetAccountOperationLogResultDto.SuccessDto(logB);
			var f2 = GetAccountOperationLogResultDto.Failure((int)AccountErrorCode.UnableToOperateDb, "A database error occurred during the operation.");

			// Assert
			Assert.NotSame(s1, f1);
			Assert.NotSame(s1, s2);
			Assert.NotSame(s1, f2);
			Assert.NotSame(f1, s2);
			Assert.NotSame(f1, f2);
			Assert.NotSame(s2, f2);
			Assert.NotSame(s1.Log, s2.Log);
			Assert.IsType<GetAccountOperationLogResultDto>(s1);
			Assert.True(s1.Success);
			Assert.Equal(0, s1.Code);
			Assert.Null(s1.Message);
			Assert.Same(logA, s1.Log);
			Assert.Equal(8000000001L, s1.Log!.OperationLogId);
			Assert.Equal(4000000001L, s1.Log!.AccountId);
			Assert.Equal(101, s1.Log!.CustomerId);
			Assert.Equal(AccountOperationType.Freeze, s1.Log!.OperationType);
			Assert.Equal<AccountStatus?>(AccountStatus.Active, s1.Log!.OldStatus);
			Assert.Equal<AccountStatus?>(AccountStatus.Frozen, s1.Log!.NewStatus);
			Assert.Equal("Administrative review", s1.Log!.Reason);
			Assert.Equal<int?>(301, s1.Log!.OperatedBy);
			Assert.Equal(operatedAtA, s1.Log!.OperatedAt);
			Assert.Equal(DateTimeKind.Utc, s1.Log!.OperatedAt.Kind);
			Assert.IsType<GetAccountOperationLogResultDto>(f1);
			Assert.False(f1.Success);
			Assert.Equal(2010, f1.Code);
			Assert.Equal("The account operation log does not exist.", f1.Message);
			Assert.Null(f1.Log);
			Assert.IsType<GetAccountOperationLogResultDto>(s2);
			Assert.True(s2.Success);
			Assert.Equal(0, s2.Code);
			Assert.Null(s2.Message);
			Assert.Same(logB, s2.Log);
			Assert.Equal(8000000002L, s2.Log!.OperationLogId);
			Assert.Equal(4000000002L, s2.Log!.AccountId);
			Assert.Equal(202, s2.Log!.CustomerId);
			Assert.Equal(AccountOperationType.Close, s2.Log!.OperationType);
			Assert.Equal<AccountStatus?>(AccountStatus.Active, s2.Log!.OldStatus);
			Assert.Equal<AccountStatus?>(AccountStatus.Closed, s2.Log!.NewStatus);
			Assert.Null(s2.Log!.Reason);
			Assert.Null(s2.Log!.OperatedBy);
			Assert.Equal(operatedAtB, s2.Log!.OperatedAt);
			Assert.Equal(DateTimeKind.Utc, s2.Log!.OperatedAt.Kind);
			Assert.IsType<GetAccountOperationLogResultDto>(f2);
			Assert.False(f2.Success);
			Assert.Equal(2999, f2.Code);
			Assert.Equal("A database error occurred during the operation.", f2.Message);
			Assert.Null(f2.Log);
		}
	}
}