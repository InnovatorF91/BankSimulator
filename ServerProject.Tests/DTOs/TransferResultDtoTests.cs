using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class TransferResultDtoTests
	{
		// UT-SV-DTOTRANSFER-001
		[Fact]
		public void SuccessDto_ValidTransferData_ReturnsSuccessState()
		{
			// Arrange
			var createdAtA = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc);
			var groupIdA = Guid.Parse("11111111-2222-4333-8444-555555555555");

			// Act
			var dto = TransferResultDto.SuccessDto(
				groupIdA,
				5000000003L,
				6000000004L,
				4000000003L,
				7000000004L,
				125.25m,
				1000.50m,
				875.25m,
				TransactionStatus.Completed,
				CurrencyCode.USD,
				createdAtA);

			// Assert
			Assert.IsType<TransferResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.Equal(groupIdA, dto.GroupId);
			Assert.Equal(5000000003L, dto.SourceTransactionId);
			Assert.Equal(6000000004L, dto.DestinationTransactionId);
			Assert.Equal(4000000003L, dto.SourceAccountId);
			Assert.Equal(7000000004L, dto.DestinationAccountId);
			Assert.Equal(125.25m, dto.AmountDelta);
			Assert.Equal(1000.50m, dto.SourceBalanceBefore);
			Assert.Equal(875.25m, dto.SourceBalanceAfter);
			Assert.Equal(TransactionStatus.Completed, dto.Status);
			Assert.Equal(CurrencyCode.USD, dto.Currency);
			Assert.Equal(createdAtA, dto.CreatedAt);
			Assert.Equal(DateTimeKind.Utc, dto.CreatedAt.Kind);
		}

		// UT-SV-DTOTRANSFER-002
		[Fact]
		public void Failure_SameAccountTransfer_ReturnsFailureState()
		{
			// Act
			var dto = TransferResultDto.Failure((int)TransactionErrorCode.SameAccountTransfer, "SourceAccountId and DestinationAccountId cannot be the same.");

			// Assert
			Assert.IsType<TransferResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(3024, dto.Code);
			Assert.Equal("SourceAccountId and DestinationAccountId cannot be the same.", dto.Message);
			Assert.Equal(Guid.Empty, dto.GroupId);
			Assert.Equal(0L, dto.SourceTransactionId);
			Assert.Equal(0L, dto.DestinationTransactionId);
			Assert.Equal(0L, dto.SourceAccountId);
			Assert.Equal(0L, dto.DestinationAccountId);
			Assert.Equal(0m, dto.AmountDelta);
			Assert.Equal(0m, dto.SourceBalanceBefore);
			Assert.Equal(0m, dto.SourceBalanceAfter);
			Assert.Equal(TransactionStatus.Pending, dto.Status);
			Assert.Equal(CurrencyCode.JPY, dto.Currency);
			Assert.Equal(DateTime.MinValue, dto.CreatedAt);
			Assert.Equal(DateTimeKind.Unspecified, dto.CreatedAt.Kind);
		}

		// UT-SV-DTOTRANSFER-003
		[Fact]
		public void Failure_CurrencyMismatch_ReturnsFailureState()
		{
			// Act
			var dto = TransferResultDto.Failure((int)TransactionErrorCode.CurrencyMismatch, "The source and destination account currencies do not match.");

			// Assert
			Assert.IsType<TransferResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(3013, dto.Code);
			Assert.Equal("The source and destination account currencies do not match.", dto.Message);
			Assert.Equal(Guid.Empty, dto.GroupId);
			Assert.Equal(0L, dto.SourceTransactionId);
			Assert.Equal(0L, dto.DestinationTransactionId);
			Assert.Equal(0L, dto.SourceAccountId);
			Assert.Equal(0L, dto.DestinationAccountId);
			Assert.Equal(0m, dto.AmountDelta);
			Assert.Equal(0m, dto.SourceBalanceBefore);
			Assert.Equal(0m, dto.SourceBalanceAfter);
			Assert.Equal(TransactionStatus.Pending, dto.Status);
			Assert.Equal(CurrencyCode.JPY, dto.Currency);
			Assert.Equal(DateTime.MinValue, dto.CreatedAt);
			Assert.Equal(DateTimeKind.Unspecified, dto.CreatedAt.Kind);
		}

		// UT-SV-DTOTRANSFER-004
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Arrange
			var createdAtA = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc);
			var groupIdA = Guid.Parse("11111111-2222-4333-8444-555555555555");

			var createdAtB = new DateTime(2026, 12, 20, 10, 30, 45, DateTimeKind.Utc);
			var groupIdB = Guid.Parse("aaaaaaaa-bbbb-4ccc-8ddd-eeeeeeeeeeee");

			// Act
			var s1 = TransferResultDto.SuccessDto(
				groupIdA,
				5000000003L,
				6000000004L,
				4000000003L,
				7000000004L,
				125.25m,
				1000.50m,
				875.25m,
				TransactionStatus.Completed,
				CurrencyCode.USD,
				createdAtA);
			var f1 = TransferResultDto.Failure((int)TransactionErrorCode.SameAccountTransfer, "SourceAccountId and DestinationAccountId cannot be the same.");
			var s2 = TransferResultDto.SuccessDto(
				groupIdB,
				5000000013L,
				6000000014L,
				4000000013L,
				7000000014L,
				72.34m,
				987.65m,
				915.31m,
				TransactionStatus.Failed,
				CurrencyCode.EUR,
				createdAtB);
			var f2 = TransferResultDto.Failure((int)TransactionErrorCode.CurrencyMismatch, "The source and destination account currencies do not match.");

			// Assert
			Assert.NotSame(s1, f1);
			Assert.NotSame(s1, s2);
			Assert.NotSame(s1, f2);
			Assert.NotSame(f1, s2);
			Assert.NotSame(f1, f2);
			Assert.NotSame(s2, f2);

			Assert.IsType<TransferResultDto>(s1);
			Assert.True(s1.Success);
			Assert.Equal(0, s1.Code);
			Assert.Null(s1.Message);
			Assert.Equal(groupIdA, s1.GroupId);
			Assert.Equal(5000000003L, s1.SourceTransactionId);
			Assert.Equal(6000000004L, s1.DestinationTransactionId);
			Assert.Equal(4000000003L, s1.SourceAccountId);
			Assert.Equal(7000000004L, s1.DestinationAccountId);
			Assert.Equal(125.25m, s1.AmountDelta);
			Assert.Equal(1000.50m, s1.SourceBalanceBefore);
			Assert.Equal(875.25m, s1.SourceBalanceAfter);
			Assert.Equal(TransactionStatus.Completed, s1.Status);
			Assert.Equal(CurrencyCode.USD, s1.Currency);
			Assert.Equal(createdAtA, s1.CreatedAt);
			Assert.Equal(DateTimeKind.Utc, s1.CreatedAt.Kind);

			Assert.IsType<TransferResultDto>(f1);
			Assert.False(f1.Success);
			Assert.Equal(3024, f1.Code);
			Assert.Equal("SourceAccountId and DestinationAccountId cannot be the same.", f1.Message);
			Assert.Equal(Guid.Empty, f1.GroupId);
			Assert.Equal(0L, f1.SourceTransactionId);
			Assert.Equal(0L, f1.DestinationTransactionId);
			Assert.Equal(0L, f1.SourceAccountId);
			Assert.Equal(0L, f1.DestinationAccountId);
			Assert.Equal(0m, f1.AmountDelta);
			Assert.Equal(0m, f1.SourceBalanceBefore);
			Assert.Equal(0m, f1.SourceBalanceAfter);
			Assert.Equal(TransactionStatus.Pending, f1.Status);
			Assert.Equal(CurrencyCode.JPY, f1.Currency);
			Assert.Equal(DateTime.MinValue, f1.CreatedAt);
			Assert.Equal(DateTimeKind.Unspecified, f1.CreatedAt.Kind);

			Assert.IsType<TransferResultDto>(s2);
			Assert.True(s2.Success);
			Assert.Equal(0, s2.Code);
			Assert.Null(s2.Message);
			Assert.Equal(groupIdB, s2.GroupId);
			Assert.Equal(5000000013L, s2.SourceTransactionId);
			Assert.Equal(6000000014L, s2.DestinationTransactionId);
			Assert.Equal(4000000013L, s2.SourceAccountId);
			Assert.Equal(7000000014L, s2.DestinationAccountId);
			Assert.Equal(72.34m, s2.AmountDelta);
			Assert.Equal(987.65m, s2.SourceBalanceBefore);
			Assert.Equal(915.31m, s2.SourceBalanceAfter);
			Assert.Equal(TransactionStatus.Failed, s2.Status);
			Assert.Equal(CurrencyCode.EUR, s2.Currency);
			Assert.Equal(createdAtB, s2.CreatedAt);
			Assert.Equal(DateTimeKind.Utc, s2.CreatedAt.Kind);

			Assert.IsType<TransferResultDto>(f2);
			Assert.False(f2.Success);
			Assert.Equal(3013, f2.Code);
			Assert.Equal("The source and destination account currencies do not match.", f2.Message);
			Assert.Equal(Guid.Empty, f2.GroupId);
			Assert.Equal(0L, f2.SourceTransactionId);
			Assert.Equal(0L, f2.DestinationTransactionId);
			Assert.Equal(0L, f2.SourceAccountId);
			Assert.Equal(0L, f2.DestinationAccountId);
			Assert.Equal(0m, f2.AmountDelta);
			Assert.Equal(0m, f2.SourceBalanceBefore);
			Assert.Equal(0m, f2.SourceBalanceAfter);
			Assert.Equal(TransactionStatus.Pending, f2.Status);
			Assert.Equal(CurrencyCode.JPY, f2.Currency);
			Assert.Equal(DateTime.MinValue, f2.CreatedAt);
			Assert.Equal(DateTimeKind.Unspecified, f2.CreatedAt.Kind);
		}
	}
}