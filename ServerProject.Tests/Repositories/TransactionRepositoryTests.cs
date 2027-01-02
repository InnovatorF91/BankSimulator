using System.Data;
using System.Data.Common;
using Microsoft.Extensions.Logging;
using Moq;
using ServerProject.Common;
using ServerProject.Entities;
using ServerProject.Repositories;
using ServerProject.Tests.Repositories.TestSupport;
using ShareProject.Common;

namespace ServerProject.Tests.Repositories
{
	public class TransactionRepositoryTests
	{
		private static readonly DateTime FromDate = new(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);
		private static readonly DateTime ToDate = new(2026, 12, 4, 0, 0, 0, DateTimeKind.Utc);
		private static readonly DateTime D1 = new(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc);
		private static readonly DateTime D2 = new(2026, 12, 2, 9, 0, 0, DateTimeKind.Utc);
		private static readonly DateTime D3 = new(2026, 12, 3, 9, 0, 0, DateTimeKind.Utc);
		private static readonly Guid GroupId = Guid.Parse("11111111-2222-3333-4444-555555555555");

		// UT-SV-TXREPO-001
		[Fact]
		public async Task GetTransactionById_SingleRow_ReturnsMappedEntity()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var expected = CreateT1();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetTransactionById(1001L);

			// Assert
			AssertEntity(expected, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionById), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("TransactionId", 1001L));
		}

		// UT-SV-TXREPO-002
		[Fact]
		public async Task GetTransactionById_NoRows_ReturnsNull()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false);
			using var table = CreateTable();
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetTransactionById(1001L);

			// Assert
			Assert.Null(actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionById), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("TransactionId", 1001L));
		}

		// UT-SV-TXREPO-003
		[Fact]
		public async Task GetTransactionById_MultipleRows_ThrowsInvalidOperationException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var expected = CreateT1();
			using var table = CreateTable(expected, expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await Assert.ThrowsAsync<InvalidOperationException>(
				() => scope.Sut.GetTransactionById(1001L));

			// Assert
			Assert.IsType<InvalidOperationException>(actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionById), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("TransactionId", 1001L));
		}

		// UT-SV-TXREPO-004
		[Fact]
		public async Task GetTransactionById_DatabaseThrows_PropagatesOriginalException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Reader, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.GetTransactionById(1001L));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionById), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("TransactionId", 1001L));
		}

		// UT-SV-TXREPO-005
		[Fact]
		public async Task GetTransactionById_StartLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.Start);
			var expected = CreateT1();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetTransactionById(1001L);

			// Assert
			AssertEntity(expected, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionById), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("TransactionId", 1001L));
		}

		// UT-SV-TXREPO-006
		[Fact]
		public async Task GetTransactionById_EndLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false, logFailure: LogFailure.End);
			var expected = CreateT1();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetTransactionById(1001L);

			// Assert
			AssertEntity(expected, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionById), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("TransactionId", 1001L));
		}

		// UT-SV-TXREPO-007
		[Fact]
		public async Task GetTransactionById_EndLogThrows_PreservesOriginalDatabaseException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Reader, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.GetTransactionById(1001L));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionById), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("TransactionId", 1001L));
		}

		// UT-SV-TXREPO-008
		[Fact]
		public async Task InsertTransaction_PositiveId_ReturnsIdAndLogsCompleted()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var transaction = CreateI3();
			var expectedInput = CreateI3();
			scope.Connection.EnqueueScalar(1003L);

			// Act
			var actual = await scope.Sut.InsertTransaction(transaction);

			// Assert
			Assert.Equal(1003L, actual);
			AssertEntity(expectedInput, transaction);
			scope.AssertExecution(
				nameof(TransactionRepository.InsertTransaction), FakeDbOperation.Scalar,
				LogOutcome.Completed,
				InsertParameters(expectedInput));
		}

		// UT-SV-TXREPO-009
		[Fact]
		public async Task InsertTransaction_ZeroId_ReturnsZeroAndLogsFailed()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false);
			var transaction = CreateI1();
			var expectedInput = CreateI1();
			scope.Connection.EnqueueScalar(0L);

			// Act
			var actual = await scope.Sut.InsertTransaction(transaction);

			// Assert
			Assert.Equal(0L, actual);
			AssertEntity(expectedInput, transaction);
			scope.AssertExecution(
				nameof(TransactionRepository.InsertTransaction), FakeDbOperation.Scalar,
				LogOutcome.Failed,
				InsertParameters(expectedInput));
		}

		// UT-SV-TXREPO-010
		[Fact]
		public async Task InsertTransaction_NegativeId_ReturnsNegativeIdAndLogsFailed()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var transaction = CreateI3();
			var expectedInput = CreateI3();
			scope.Connection.EnqueueScalar(-1L);

			// Act
			var actual = await scope.Sut.InsertTransaction(transaction);

			// Assert
			Assert.Equal(-1L, actual);
			AssertEntity(expectedInput, transaction);
			scope.AssertExecution(
				nameof(TransactionRepository.InsertTransaction), FakeDbOperation.Scalar,
				LogOutcome.Failed,
				InsertParameters(expectedInput));
		}

		// UT-SV-TXREPO-011
		[Fact]
		public async Task InsertTransaction_NoScalarResult_ReturnsZeroAndLogsFailed()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false);
			var transaction = CreateI1();
			var expectedInput = CreateI1();
			scope.Connection.EnqueueScalar(null);

			// Act
			var actual = await scope.Sut.InsertTransaction(transaction);

			// Assert
			Assert.Equal(0L, actual);
			AssertEntity(expectedInput, transaction);
			scope.AssertExecution(
				nameof(TransactionRepository.InsertTransaction), FakeDbOperation.Scalar,
				LogOutcome.Failed,
				InsertParameters(expectedInput));
		}

		// UT-SV-TXREPO-012
		[Fact]
		public async Task InsertTransaction_DatabaseThrows_PropagatesOriginalException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var transaction = CreateI3();
			var expectedInput = CreateI3();
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Scalar, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.InsertTransaction(transaction));

			// Assert
			Assert.Same(dbException, actual);
			AssertEntity(expectedInput, transaction);
			scope.AssertExecution(
				nameof(TransactionRepository.InsertTransaction), FakeDbOperation.Scalar,
				LogOutcome.Failed,
				InsertParameters(expectedInput));
		}

		// UT-SV-TXREPO-013
		[Fact]
		public async Task InsertTransaction_StartLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.Start);
			var transaction = CreateI3();
			var expectedInput = CreateI3();
			scope.Connection.EnqueueScalar(1003L);

			// Act
			var actual = await scope.Sut.InsertTransaction(transaction);

			// Assert
			Assert.Equal(1003L, actual);
			AssertEntity(expectedInput, transaction);
			scope.AssertExecution(
				nameof(TransactionRepository.InsertTransaction), FakeDbOperation.Scalar,
				LogOutcome.Completed,
				InsertParameters(expectedInput));
		}

		// UT-SV-TXREPO-014
		[Fact]
		public async Task InsertTransaction_EndLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false, logFailure: LogFailure.End);
			var transaction = CreateI3();
			var expectedInput = CreateI3();
			scope.Connection.EnqueueScalar(1003L);

			// Act
			var actual = await scope.Sut.InsertTransaction(transaction);

			// Assert
			Assert.Equal(1003L, actual);
			AssertEntity(expectedInput, transaction);
			scope.AssertExecution(
				nameof(TransactionRepository.InsertTransaction), FakeDbOperation.Scalar,
				LogOutcome.Completed,
				InsertParameters(expectedInput));
		}

		// UT-SV-TXREPO-015
		[Fact]
		public async Task InsertTransaction_EndLogThrows_PreservesOriginalDatabaseException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var transaction = CreateI3();
			var expectedInput = CreateI3();
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Scalar, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.InsertTransaction(transaction));

			// Assert
			Assert.Same(dbException, actual);
			AssertEntity(expectedInput, transaction);
			scope.AssertExecution(
				nameof(TransactionRepository.InsertTransaction), FakeDbOperation.Scalar,
				LogOutcome.Failed,
				InsertParameters(expectedInput));
		}

		// UT-SV-TXREPO-016
		[Fact]
		public async Task GetAmountDeltaByTransactionId_PositiveAmount_ReturnsAmount()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueScalar(5000.25m);

			// Act
			var actual = await scope.Sut.GetAmountDeltaByTransactionId(1001L);

			// Assert
			Assert.Equal(5000.25m, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetAmountDeltaByTransactionId), FakeDbOperation.Scalar,
				LogOutcome.Completed,
				("TransactionId", 1001L));
		}

		// UT-SV-TXREPO-017
		[Fact]
		public async Task GetAmountDeltaByTransactionId_NegativeAmount_ReturnsAmount()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false);
			scope.Connection.EnqueueScalar(-2000.50m);

			// Act
			var actual = await scope.Sut.GetAmountDeltaByTransactionId(1001L);

			// Assert
			Assert.Equal(-2000.50m, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetAmountDeltaByTransactionId), FakeDbOperation.Scalar,
				LogOutcome.Completed,
				("TransactionId", 1001L));
		}

		// UT-SV-TXREPO-018
		[Fact]
		public async Task GetAmountDeltaByTransactionId_ZeroAmount_ReturnsZero()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueScalar(0m);

			// Act
			var actual = await scope.Sut.GetAmountDeltaByTransactionId(1001L);

			// Assert
			Assert.Equal(0m, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetAmountDeltaByTransactionId), FakeDbOperation.Scalar,
				LogOutcome.Completed,
				("TransactionId", 1001L));
		}

		// UT-SV-TXREPO-019
		[Fact]
		public async Task GetAmountDeltaByTransactionId_NoScalarResult_ReturnsZero()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false);
			scope.Connection.EnqueueScalar(null);

			// Act
			var actual = await scope.Sut.GetAmountDeltaByTransactionId(1001L);

			// Assert
			Assert.Equal(0m, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetAmountDeltaByTransactionId), FakeDbOperation.Scalar,
				LogOutcome.Completed,
				("TransactionId", 1001L));
		}

		// UT-SV-TXREPO-020
		[Fact]
		public async Task GetAmountDeltaByTransactionId_DatabaseThrows_PropagatesOriginalException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Scalar, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.GetAmountDeltaByTransactionId(1001L));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetAmountDeltaByTransactionId), FakeDbOperation.Scalar,
				LogOutcome.Failed,
				("TransactionId", 1001L));
		}

		// UT-SV-TXREPO-021
		[Fact]
		public async Task GetAmountDeltaByTransactionId_StartLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.Start);
			scope.Connection.EnqueueScalar(5000.25m);

			// Act
			var actual = await scope.Sut.GetAmountDeltaByTransactionId(1001L);

			// Assert
			Assert.Equal(5000.25m, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetAmountDeltaByTransactionId), FakeDbOperation.Scalar,
				LogOutcome.Completed,
				("TransactionId", 1001L));
		}

		// UT-SV-TXREPO-022
		[Fact]
		public async Task GetAmountDeltaByTransactionId_EndLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false, logFailure: LogFailure.End);
			scope.Connection.EnqueueScalar(5000.25m);

			// Act
			var actual = await scope.Sut.GetAmountDeltaByTransactionId(1001L);

			// Assert
			Assert.Equal(5000.25m, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetAmountDeltaByTransactionId), FakeDbOperation.Scalar,
				LogOutcome.Completed,
				("TransactionId", 1001L));
		}

		// UT-SV-TXREPO-023
		[Fact]
		public async Task GetAmountDeltaByTransactionId_EndLogThrows_PreservesOriginalDatabaseException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Scalar, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.GetAmountDeltaByTransactionId(1001L));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetAmountDeltaByTransactionId), FakeDbOperation.Scalar,
				LogOutcome.Failed,
				("TransactionId", 1001L));
		}

		// UT-SV-TXREPO-024
		[Fact]
		public async Task GetTransactionByIdAndAccountId_SingleRow_ReturnsMappedEntity()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var expected = CreateT3();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetTransactionByIdAndAccountId(1003L, 2001L);

			// Assert
			AssertEntity(expected, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionByIdAndAccountId), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("TransactionId", 1003L), ("AccountId", 2001L));
		}

		// UT-SV-TXREPO-025
		[Fact]
		public async Task GetTransactionByIdAndAccountId_NoRows_ReturnsNull()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false);
			using var table = CreateTable();
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetTransactionByIdAndAccountId(1003L, 2001L);

			// Assert
			Assert.Null(actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionByIdAndAccountId), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("TransactionId", 1003L), ("AccountId", 2001L));
		}

		// UT-SV-TXREPO-026
		[Fact]
		public async Task GetTransactionByIdAndAccountId_MultipleRows_ThrowsInvalidOperationException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var expected = CreateT3();
			using var table = CreateTable(expected, expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await Assert.ThrowsAsync<InvalidOperationException>(
				() => scope.Sut.GetTransactionByIdAndAccountId(1003L, 2001L));

			// Assert
			Assert.IsType<InvalidOperationException>(actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionByIdAndAccountId), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("TransactionId", 1003L), ("AccountId", 2001L));
		}

		// UT-SV-TXREPO-027
		[Fact]
		public async Task GetTransactionByIdAndAccountId_DatabaseThrows_PropagatesOriginalException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Reader, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.GetTransactionByIdAndAccountId(1003L, 2001L));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionByIdAndAccountId), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("TransactionId", 1003L), ("AccountId", 2001L));
		}

		// UT-SV-TXREPO-028
		[Fact]
		public async Task GetTransactionByIdAndAccountId_StartLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.Start);
			var expected = CreateT3();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetTransactionByIdAndAccountId(1003L, 2001L);

			// Assert
			AssertEntity(expected, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionByIdAndAccountId), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("TransactionId", 1003L), ("AccountId", 2001L));
		}

		// UT-SV-TXREPO-029
		[Fact]
		public async Task GetTransactionByIdAndAccountId_EndLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false, logFailure: LogFailure.End);
			var expected = CreateT3();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetTransactionByIdAndAccountId(1003L, 2001L);

			// Assert
			AssertEntity(expected, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionByIdAndAccountId), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("TransactionId", 1003L), ("AccountId", 2001L));
		}

		// UT-SV-TXREPO-030
		[Fact]
		public async Task GetTransactionByIdAndAccountId_EndLogThrows_PreservesOriginalDatabaseException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Reader, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.GetTransactionByIdAndAccountId(1003L, 2001L));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionByIdAndAccountId), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("TransactionId", 1003L), ("AccountId", 2001L));
		}

		// UT-SV-TXREPO-031
		[Fact]
		public async Task GetTransactionsByAccountId_AllFilters_MultipleRows_ReturnsMappedList()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var expected = new[] { CreateT2(), CreateT1() };
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetTransactionsByAccountId(2001L, FromDate, ToDate, TransactionType.Deposit, TransactionStatus.Completed);

			// Assert
			AssertEntities(expected, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionsByAccountId), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("AccountId", 2001L),
				("From", FromDate), ("To", ToDate),
				("TransactionType", (int)TransactionType.Deposit), ("Status", (int)TransactionStatus.Completed));
		}

		// UT-SV-TXREPO-032
		[Fact]
		public async Task GetTransactionsByAccountId_NoFilters_NoRows_ReturnsEmptyList()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false);
			using var table = CreateTable();
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetTransactionsByAccountId(2001L, null, null, null, null);

			// Assert
			Assert.NotNull(actual);
			Assert.Empty(actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionsByAccountId), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("AccountId", 2001L),
				("From", DBNull.Value), ("To", DBNull.Value),
				("TransactionType", DBNull.Value), ("Status", DBNull.Value));
		}

		// UT-SV-TXREPO-033
		[Fact]
		public async Task GetTransactionsByAccountId_MixedFilters_SingleRow_ReturnsMappedList()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var expected = new[] { CreateT1() };
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetTransactionsByAccountId(2001L, FromDate, null, null, TransactionStatus.Completed);

			// Assert
			AssertEntities(expected, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionsByAccountId), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("AccountId", 2001L),
				("From", FromDate), ("To", DBNull.Value),
				("TransactionType", DBNull.Value), ("Status", (int)TransactionStatus.Completed));
		}

		// UT-SV-TXREPO-034
		[Fact]
		public async Task GetTransactionsByAccountId_DatabaseThrows_PropagatesOriginalException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Reader, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.GetTransactionsByAccountId(2001L, FromDate, ToDate, TransactionType.Deposit, TransactionStatus.Completed));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionsByAccountId), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("AccountId", 2001L),
				("From", FromDate), ("To", ToDate),
				("TransactionType", (int)TransactionType.Deposit), ("Status", (int)TransactionStatus.Completed));
		}

		// UT-SV-TXREPO-035
		[Fact]
		public async Task GetTransactionsByAccountId_StartLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.Start);
			var expected = new[] { CreateT2(), CreateT1() };
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetTransactionsByAccountId(2001L, FromDate, ToDate, TransactionType.Deposit, TransactionStatus.Completed);

			// Assert
			AssertEntities(expected, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionsByAccountId), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("AccountId", 2001L),
				("From", FromDate), ("To", ToDate),
				("TransactionType", (int)TransactionType.Deposit), ("Status", (int)TransactionStatus.Completed));
		}

		// UT-SV-TXREPO-036
		[Fact]
		public async Task GetTransactionsByAccountId_EndLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false, logFailure: LogFailure.End);
			var expected = new[] { CreateT2(), CreateT1() };
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetTransactionsByAccountId(2001L, FromDate, ToDate, TransactionType.Deposit, TransactionStatus.Completed);

			// Assert
			AssertEntities(expected, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionsByAccountId), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("AccountId", 2001L),
				("From", FromDate), ("To", ToDate),
				("TransactionType", (int)TransactionType.Deposit), ("Status", (int)TransactionStatus.Completed));
		}

		// UT-SV-TXREPO-037
		[Fact]
		public async Task GetTransactionsByAccountId_EndLogThrows_PreservesOriginalDatabaseException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Reader, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.GetTransactionsByAccountId(2001L, FromDate, ToDate, TransactionType.Deposit, TransactionStatus.Completed));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionsByAccountId), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("AccountId", 2001L),
				("From", FromDate), ("To", ToDate),
				("TransactionType", (int)TransactionType.Deposit), ("Status", (int)TransactionStatus.Completed));
		}

		// UT-SV-TXREPO-038
		[Fact]
		public async Task GetTransactionsByGroupId_MultipleRows_ReturnsMappedList()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var expected = new[] { CreateT3(), CreateT4() };
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetTransactionsByGroupId(GroupId);

			// Assert
			AssertEntities(expected, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionsByGroupId), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("GroupId", GroupId));
		}

		// UT-SV-TXREPO-039
		[Fact]
		public async Task GetTransactionsByGroupId_NoRows_ReturnsEmptyList()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false);
			using var table = CreateTable();
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetTransactionsByGroupId(GroupId);

			// Assert
			Assert.NotNull(actual);
			Assert.Empty(actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionsByGroupId), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("GroupId", GroupId));
		}

		// UT-SV-TXREPO-040
		[Fact]
		public async Task GetTransactionsByGroupId_DatabaseThrows_PropagatesOriginalException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Reader, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.GetTransactionsByGroupId(GroupId));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionsByGroupId), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("GroupId", GroupId));
		}

		// UT-SV-TXREPO-041
		[Fact]
		public async Task GetTransactionsByGroupId_StartLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.Start);
			var expected = new[] { CreateT3(), CreateT4() };
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetTransactionsByGroupId(GroupId);

			// Assert
			AssertEntities(expected, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionsByGroupId), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("GroupId", GroupId));
		}

		// UT-SV-TXREPO-042
		[Fact]
		public async Task GetTransactionsByGroupId_EndLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false, logFailure: LogFailure.End);
			var expected = new[] { CreateT3(), CreateT4() };
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetTransactionsByGroupId(GroupId);

			// Assert
			AssertEntities(expected, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionsByGroupId), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("GroupId", GroupId));
		}

		// UT-SV-TXREPO-043
		[Fact]
		public async Task GetTransactionsByGroupId_EndLogThrows_PreservesOriginalDatabaseException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Reader, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.GetTransactionsByGroupId(GroupId));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionsByGroupId), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("GroupId", GroupId));
		}

		// UT-SV-TXREPO-044
		[Fact]
		public async Task DataAccess_Reassigned_UsesNewConnectionAndTransaction()
		{
			// Arrange
			var originalConnection = new FakeDbConnection();
			var originalDataAccess = RepositoryTestHelper.CreateDataAccessMock(originalConnection);
			var scope = new RepositoryTestScope(useTransaction: true);
			ITransactionRepository sut = new TransactionRepository(
				originalDataAccess.Object, scope.Logger.Object);
			var expected = CreateT1();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			sut.DataAccess = scope.DataAccess.Object;
			var actual = await sut.GetTransactionById(1001L);

			// Assert
			AssertEntity(expected, actual);
			Assert.Empty(originalConnection.Executions);
			Assert.Equal(0, originalConnection.PendingCount);
			Assert.Equal(0, originalConnection.OpenCount);
			Assert.Equal(0, originalConnection.CloseCount);
			originalDataAccess.VerifyNoOtherCalls();
			scope.AssertExecution(
				nameof(TransactionRepository.GetTransactionById), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("TransactionId", 1001L));
		}


		#region 共通テストデータ（仕様書 3.2 / 3.3）

		private static TransactionEntity CreateT1()
		{
			return new TransactionEntity
			{
				TransactionId = 1001L,
				AccountId = 2001L,
				TransactionType = TransactionType.Deposit,
				AmountDelta = 5000m,
				RelatedAccount = null,
				CreateAt = D1,
				Status = TransactionStatus.Completed,
				GroupId = null,
				Note = "deposit",
				Currency = "JPY",
				BalanceBefore = 10000m,
				BalanceAfter = 15000m
			};
		}

		private static TransactionEntity CreateT2()
		{
			return new TransactionEntity
			{
				TransactionId = 1002L,
				AccountId = 2001L,
				TransactionType = TransactionType.Deposit,
				AmountDelta = 2000m,
				RelatedAccount = null,
				CreateAt = D2,
				Status = TransactionStatus.Completed,
				GroupId = null,
				Note = null,
				Currency = "JPY",
				BalanceBefore = 15000m,
				BalanceAfter = 17000m
			};
		}

		private static TransactionEntity CreateT3()
		{
			return new TransactionEntity
			{
				TransactionId = 1003L,
				AccountId = 2001L,
				TransactionType = TransactionType.Transfer,
				AmountDelta = -1500m,
				RelatedAccount = 2002L,
				CreateAt = D3,
				Status = TransactionStatus.Completed,
				GroupId = GroupId,
				Note = "transfer out",
				Currency = "JPY",
				BalanceBefore = 17000m,
				BalanceAfter = 15500m
			};
		}

		private static TransactionEntity CreateT4()
		{
			return new TransactionEntity
			{
				TransactionId = 1004L,
				AccountId = 2002L,
				TransactionType = TransactionType.Transfer,
				AmountDelta = 1500m,
				RelatedAccount = 2001L,
				CreateAt = D3,
				Status = TransactionStatus.Completed,
				GroupId = GroupId,
				Note = "transfer in",
				Currency = "JPY",
				BalanceBefore = 5000m,
				BalanceAfter = 6500m
			};
		}

		private static TransactionEntity CreateI1()
		{
			var transaction = CreateT1();
			transaction.TransactionId = 0L;
			return transaction;
		}

		private static TransactionEntity CreateI3()
		{
			var transaction = CreateT3();
			transaction.TransactionId = 0L;
			return transaction;
		}

		/// <summary>
		/// 构造与 CLR 属性对应的查询结果。不改变 Dapper 的全局映射设置。
		/// 即使没有记录，也保留相同的列定义。
		/// </summary>
		private static DataTable CreateTable(params TransactionEntity[] rows)
		{
			var table = new DataTable();
			table.Columns.Add(nameof(TransactionEntity.TransactionId), typeof(long));
			table.Columns.Add(nameof(TransactionEntity.AccountId), typeof(long));
			table.Columns.Add(nameof(TransactionEntity.TransactionType), typeof(int));
			table.Columns.Add(nameof(TransactionEntity.AmountDelta), typeof(decimal));
			table.Columns.Add(nameof(TransactionEntity.RelatedAccount), typeof(long));
			table.Columns.Add(nameof(TransactionEntity.CreateAt), typeof(DateTime))
				.DateTimeMode = DataSetDateTime.Utc;
			table.Columns.Add(nameof(TransactionEntity.Status), typeof(int));
			table.Columns.Add(nameof(TransactionEntity.GroupId), typeof(Guid));
			table.Columns.Add(nameof(TransactionEntity.Note), typeof(string));
			table.Columns.Add(nameof(TransactionEntity.Currency), typeof(string));
			table.Columns.Add(nameof(TransactionEntity.BalanceBefore), typeof(decimal));
			table.Columns.Add(nameof(TransactionEntity.BalanceAfter), typeof(decimal));

			foreach (var row in rows)
			{
				table.Rows.Add(
					row.TransactionId,
					row.AccountId,
					(int)row.TransactionType,
					row.AmountDelta,
					DbValue(row.RelatedAccount),
					row.CreateAt,
					(int)row.Status,
					DbValue(row.GroupId),
					DbValue(row.Note),
					row.Currency,
					row.BalanceBefore,
					row.BalanceAfter);
			}

			return table;
		}

		private static object DbValue(object? value)
		{
			return value ?? DBNull.Value;
		}

		private static (string Name, object? Value)[] InsertParameters(
			TransactionEntity expected)
		{
			return new (string Name, object? Value)[]
			{
				("AccountId", expected.AccountId),
				("TransactionType", (int)expected.TransactionType),
				("AmountDelta", expected.AmountDelta),
				("RelatedAccount", DbValue(expected.RelatedAccount)),
				("CreateAt", expected.CreateAt),
				("Status", (int)expected.Status),
				("Note", DbValue(expected.Note)),
				("GroupId", DbValue(expected.GroupId)),
				("Currency", expected.Currency),
				("BalanceBefore", expected.BalanceBefore),
				("BalanceAfter", expected.BalanceAfter)
			};
		}

		#endregion

		#region 共通 Assert

		/// <summary>
		/// 验证 Dapper 映射后的全部属性，或 INSERT 输入对象未被改变。
		/// </summary>
		private static void AssertEntity(
			TransactionEntity expected,
			TransactionEntity? actual)
		{
			Assert.NotNull(actual);
			Assert.Equal(expected.TransactionId, actual.TransactionId);
			Assert.Equal(expected.AccountId, actual.AccountId);
			Assert.Equal(expected.TransactionType, actual.TransactionType);
			Assert.Equal(expected.AmountDelta, actual.AmountDelta);
			Assert.Equal(expected.RelatedAccount, actual.RelatedAccount);
			Assert.Equal(expected.CreateAt, actual.CreateAt);
			Assert.Equal(expected.CreateAt.Kind, actual.CreateAt.Kind);
			Assert.Equal(expected.Status, actual.Status);
			Assert.Equal(expected.GroupId, actual.GroupId);
			Assert.Equal(expected.Note, actual.Note);
			Assert.Equal(expected.Currency, actual.Currency);
			Assert.Equal(expected.BalanceBefore, actual.BalanceBefore);
			Assert.Equal(expected.BalanceAfter, actual.BalanceAfter);
		}

		private static void AssertEntities(
			IReadOnlyList<TransactionEntity> expected,
			List<TransactionEntity>? actual)
		{
			Assert.NotNull(actual);
			Assert.Equal(expected.Count, actual.Count);

			for (var i = 0; i < expected.Count; i++)
			{
				AssertEntity(expected[i], actual[i]);
			}
		}

		#endregion

		#region 共通测试执行环境

		private enum LogFailure
		{
			None,
			Start,
			End
		}

		private sealed record LogAttempt(
			LogLevel Level,
			object? State,
			int ExecutionCount,
			bool Throws);

		/// <summary>
		/// 每个测试用例独立创建的 Moq + ADO.NET Fake 环境。
		/// </summary>
		private sealed class RepositoryTestScope
		{
			private const string StartFormat = "START {Operation}";
			private const string EndFormat =
				"END {Operation} {Outcome} ElapsedMilliseconds={ElapsedMilliseconds} ErrorCode={ErrorCode}";

			private readonly List<LogAttempt> _logAttempts = new();
			private readonly LogFailure _logFailure;
			private readonly InvalidOperationException _logException =
				new("Simulated logging failure.");

			public FakeDbConnection Connection { get; }
			public DbTransaction? Transaction { get; }
			public Mock<IDataAccess> DataAccess { get; }
			public Mock<ILogger<TransactionRepository>> Logger { get; }
			public TransactionRepository Sut { get; }

			public RepositoryTestScope(
				bool useTransaction,
				LogFailure logFailure = LogFailure.None)
			{
				_logFailure = logFailure;
				Connection = new FakeDbConnection();
				Transaction = useTransaction
					? RepositoryTestHelper.CreateTransactionMock(Connection).Object
					: null;
				DataAccess = RepositoryTestHelper.CreateDataAccessMock(Connection, Transaction);
				Logger = RepositoryTestHelper.CreateLoggerMock<TransactionRepository>();

				Logger.Setup(x => x.Log(
						It.IsAny<LogLevel>(),
						It.IsAny<EventId>(),
						It.IsAny<It.IsAnyType>(),
						It.IsAny<Exception?>(),
						It.IsAny<Func<It.IsAnyType, Exception?, string>>()))
					.Callback(new InvocationAction(invocation =>
					{
						var level = (LogLevel)invocation.Arguments[0]!;
						var state = invocation.Arguments[2];
						var format = GetOriginalFormat(state);

						var shouldThrow =
							(_logFailure == LogFailure.Start && format == StartFormat)
							|| (_logFailure == LogFailure.End && format == EndFormat);

						// 只记录调用当时的信息，不在 Callback 内执行 Assert，
						// 防止 TryWriteLog 捕获 Xunit 的断言异常。
						_logAttempts.Add(new LogAttempt(
							level, state, Connection.Executions.Count, shouldThrow));

						if (shouldThrow)
						{
							throw _logException;
						}
					}));

				Sut = new TransactionRepository(DataAccess.Object, Logger.Object);
			}

			/// <summary>
			/// 验证 SQL、参数、执行次数、事务传递及日志输出（A-01～A-07）。
			/// </summary>
			public void AssertExecution(
				string operation,
				FakeDbOperation dbOperation,
				LogOutcome outcome,
				params (string Name, object? Value)[] expectedParameters)
			{
				// A-01 / A-03：真实产品 SQL 和 Fake 命令执行记录。
				var execution = Assert.Single(Connection.Executions);
				Assert.Equal(dbOperation, execution.Operation);
				Assert.Equal(
					RepositoryTestHelper.ReadSql("Transaction", operation),
					execution.CommandText);
				Assert.Equal(CommandType.Text, execution.CommandType);
				Assert.Equal(0, Connection.PendingCount);
				Assert.Equal(0, Connection.OpenCount);
				Assert.Equal(0, Connection.CloseCount);

				// A-02：参数名称和值全部一致，且无遗漏或多余参数。
				Assert.Equal(expectedParameters.Length, execution.Parameters.Count);
				foreach (var expected in expectedParameters)
				{
					var parameter = Assert.Single(execution.Parameters,p => p.Name == expected.Name);
				}

				// A-04：Repository 只取得并传递已有连接及事务。
				if (Transaction is null)
				{
					Assert.Null(execution.Transaction);
				}
				else
				{
					Assert.Same(Transaction, execution.Transaction);
				}

				DataAccess.VerifyGet(x => x.DbConnection, Times.Once());
				DataAccess.VerifyGet(x => x.DbTransaction, Times.Once());
				DataAccess.Verify(x => x.Commit(), Times.Never());
				DataAccess.Verify(x => x.Rollback(), Times.Never());
				DataAccess.Verify(x => x.Dispose(), Times.Never());
				DataAccess.VerifyNoOtherCalls();

				// A-05～A-07：验证日志尝试次数、结构化字段、顺序及指定异常。
				Assert.Collection(
					_logAttempts,
					start =>
					{
						Assert.Equal(LogLevel.Debug, start.Level);
						Assert.Equal(0, start.ExecutionCount);
						Assert.Equal(_logFailure == LogFailure.Start, start.Throws);

						var values = GetLogValues(start.State);
						Assert.Equal(StartFormat, Assert.IsType<string>(values["{OriginalFormat}"]));
						Assert.Equal(operation, Assert.IsType<string>(values["Operation"]));
					},
					end =>
					{
						Assert.Equal(LogLevel.Debug, end.Level);
						Assert.Equal(1, end.ExecutionCount);
						Assert.Equal(_logFailure == LogFailure.End, end.Throws);

						var values = GetLogValues(end.State);
						Assert.Equal(EndFormat, Assert.IsType<string>(values["{OriginalFormat}"]));
						Assert.Equal(operation, Assert.IsType<string>(values["Operation"]));
						Assert.Equal(outcome, Assert.IsType<LogOutcome>(values["Outcome"]));
						var elapsed = Assert.IsType<long>(values["ElapsedMilliseconds"]);
						Assert.True(elapsed >= 0);
						Assert.Null(values["ErrorCode"]);
					});

				Logger.Verify(x => x.Log(
					It.IsAny<LogLevel>(),
					It.IsAny<EventId>(),
					It.IsAny<It.IsAnyType>(),
					It.IsAny<Exception?>(),
					It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
					Times.Exactly(2));
				Logger.VerifyNoOtherCalls();
			}

			private static string? GetOriginalFormat(object? state)
			{
				// 本方法在 Callback 中调用：无法识别的 State 由事后的 Assert 检出。
				if (state is IEnumerable<KeyValuePair<string, object?>> values)
				{
					return values.FirstOrDefault(x => x.Key == "{OriginalFormat}").Value as string;
				}

				return null;
			}

			private static Dictionary<string, object?> GetLogValues(object? state)
			{
				var values = Assert.IsAssignableFrom<IEnumerable<KeyValuePair<string, object?>>>(state);
				return values.ToDictionary(x => x.Key, x => x.Value);
			}
		}

		#endregion
	}
}