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
	public class CardRepositoryTests
	{
		private static readonly DateTime D1 = new(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc);
		private static readonly DateTime D2 = new(2026, 12, 2, 9, 0, 0, DateTimeKind.Utc);
		private static readonly DateTime D3 = new(2026, 12, 3, 9, 0, 0, DateTimeKind.Utc);

		#region テストケース
		#region DeactivateAllCards

		// UT-SV-CARDREPO-001
		[Fact]
		public async Task DeactivateAllCards_ZeroRows_ReturnsZeroAndLogsCompleted()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(0);

			// Act
			var actual = await scope.Sut.DeactivateAllCards(5001L, CardStatus.Inactive, D2, D3);

			// Assert
			Assert.Equal(0, actual);
			scope.AssertExecution(
				nameof(CardRepository.DeactivateAllCards), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("AccountId", 5001L), ("Status", 1), ("DeactivatedAt", D2), ("UpdatedAt", D3));
		}

		// UT-SV-CARDREPO-002
		[Fact]
		public async Task DeactivateAllCards_OneRow_ReturnsOneAndLogsCompleted()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.DeactivateAllCards(5001L, CardStatus.Inactive, D2, D3);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CardRepository.DeactivateAllCards), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("AccountId", 5001L), ("Status", 1), ("DeactivatedAt", D2), ("UpdatedAt", D3));
		}

		// UT-SV-CARDREPO-003
		[Fact]
		public async Task DeactivateAllCards_MultipleRows_ReturnsCountAndLogsCompleted()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(3);

			// Act
			var actual = await scope.Sut.DeactivateAllCards(5001L, CardStatus.Inactive, D2, D3);

			// Assert
			Assert.Equal(3, actual);
			scope.AssertExecution(
				nameof(CardRepository.DeactivateAllCards), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("AccountId", 5001L), ("Status", 1), ("DeactivatedAt", D2), ("UpdatedAt", D3));
		}

		// UT-SV-CARDREPO-004
		[Fact]
		public async Task DeactivateAllCards_DatabaseThrows_PropagatesOriginalException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.NonQuery, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.DeactivateAllCards(5001L, CardStatus.Inactive, D2, D3));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CardRepository.DeactivateAllCards), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("AccountId", 5001L), ("Status", 1), ("DeactivatedAt", D2), ("UpdatedAt", D3));
		}

		// UT-SV-CARDREPO-005
		[Fact]
		public async Task DeactivateAllCards_StartLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.Start);
			scope.Connection.EnqueueNonQuery(3);

			// Act
			var actual = await scope.Sut.DeactivateAllCards(5001L, CardStatus.Inactive, D2, D3);

			// Assert
			Assert.Equal(3, actual);
			scope.AssertExecution(
				nameof(CardRepository.DeactivateAllCards), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("AccountId", 5001L), ("Status", 1), ("DeactivatedAt", D2), ("UpdatedAt", D3));
		}

		// UT-SV-CARDREPO-006
		[Fact]
		public async Task DeactivateAllCards_EndLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			scope.Connection.EnqueueNonQuery(3);

			// Act
			var actual = await scope.Sut.DeactivateAllCards(5001L, CardStatus.Inactive, D2, D3);

			// Assert
			Assert.Equal(3, actual);
			scope.AssertExecution(
				nameof(CardRepository.DeactivateAllCards), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("AccountId", 5001L), ("Status", 1), ("DeactivatedAt", D2), ("UpdatedAt", D3));
		}

		// UT-SV-CARDREPO-007
		[Fact]
		public async Task DeactivateAllCards_EndLogThrows_PreservesOriginalDatabaseException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.NonQuery, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.DeactivateAllCards(5001L, CardStatus.Inactive, D2, D3));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CardRepository.DeactivateAllCards), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("AccountId", 5001L), ("Status", 1), ("DeactivatedAt", D2), ("UpdatedAt", D3));
		}
		#endregion

		#region GetCardById

		// UT-SV-CARDREPO-008
		[Fact]
		public async Task GetCardById_SingleRow_ReturnsMappedEntity()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var expected = CreateC1();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCardById(9001L);

			// Assert
			AssertEntity(expected, actual);
			scope.AssertExecution(
				nameof(CardRepository.GetCardById), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("CardId", 9001L));
		}

		// UT-SV-CARDREPO-009
		[Fact]
		public async Task GetCardById_NullableFields_ReturnsMappedEntity()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var expected = CreateC2();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCardById(9002L);

			// Assert
			AssertEntity(expected, actual);
			scope.AssertExecution(
				nameof(CardRepository.GetCardById), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("CardId", 9002L));
		}

		// UT-SV-CARDREPO-010
		[Fact]
		public async Task GetCardById_NoRows_ReturnsNull()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false);
			using var table = CreateTable();
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCardById(9001L);

			// Assert
			Assert.Null(actual);
			scope.AssertExecution(
				nameof(CardRepository.GetCardById), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("CardId", 9001L));
		}

		// UT-SV-CARDREPO-011
		[Fact]
		public async Task GetCardById_MultipleRows_ThrowsInvalidOperationException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var expected = CreateC1();
			using var table = CreateTable(expected, expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await Assert.ThrowsAsync<InvalidOperationException>(
				() => scope.Sut.GetCardById(9001L));

			// Assert
			Assert.IsType<InvalidOperationException>(actual);
			scope.AssertExecution(
				nameof(CardRepository.GetCardById), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("CardId", 9001L));
		}

		// UT-SV-CARDREPO-012
		[Fact]
		public async Task GetCardById_DatabaseThrows_PropagatesOriginalException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Reader, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.GetCardById(9001L));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CardRepository.GetCardById), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("CardId", 9001L));
		}

		// UT-SV-CARDREPO-013
		[Fact]
		public async Task GetCardById_StartLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.Start);
			var expected = CreateC1();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCardById(9001L);

			// Assert
			AssertEntity(expected, actual);
			scope.AssertExecution(
				nameof(CardRepository.GetCardById), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("CardId", 9001L));
		}

		// UT-SV-CARDREPO-014
		[Fact]
		public async Task GetCardById_EndLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var expected = CreateC1();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCardById(9001L);

			// Assert
			AssertEntity(expected, actual);
			scope.AssertExecution(
				nameof(CardRepository.GetCardById), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("CardId", 9001L));
		}

		// UT-SV-CARDREPO-015
		[Fact]
		public async Task GetCardById_EndLogThrows_PreservesOriginalDatabaseException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Reader, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.GetCardById(9001L));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CardRepository.GetCardById), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("CardId", 9001L));
		}
		#endregion

		#region GetCardsByAccountId

		// UT-SV-CARDREPO-016
		[Fact]
		public async Task GetCardsByAccountId_NoRows_ReturnsEmptyList()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false);
			using var table = CreateTable();
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCardsByAccountId(5001L);

			// Assert
			Assert.Empty(Assert.IsType<List<CardEntity>>(actual));
			scope.AssertExecution(
				nameof(CardRepository.GetCardsByAccountId), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("AccountId", 5001L));
		}

		// UT-SV-CARDREPO-017
		[Fact]
		public async Task GetCardsByAccountId_SingleRow_ReturnsMappedList()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var expected = CreateC1();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCardsByAccountId(5001L);

			// Assert
			AssertEntity(expected, Assert.Single(Assert.IsType<List<CardEntity>>(actual)));
			scope.AssertExecution(
				nameof(CardRepository.GetCardsByAccountId), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("AccountId", 5001L));
		}

		// UT-SV-CARDREPO-018
		[Fact]
		public async Task GetCardsByAccountId_MultipleRows_ReturnsMappedListInReaderOrder()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var first = CreateC2();
			var second = CreateC1();
			using var table = CreateTable(first, second);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCardsByAccountId(5001L);

			// Assert
			Assert.Collection(Assert.IsType<List<CardEntity>>(actual),
				item => AssertEntity(first, item),
				item => AssertEntity(second, item));
			scope.AssertExecution(
				nameof(CardRepository.GetCardsByAccountId), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("AccountId", 5001L));
		}

		// UT-SV-CARDREPO-019
		[Fact]
		public async Task GetCardsByAccountId_DatabaseThrows_PropagatesOriginalException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Reader, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.GetCardsByAccountId(5001L));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CardRepository.GetCardsByAccountId), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("AccountId", 5001L));
		}

		// UT-SV-CARDREPO-020
		[Fact]
		public async Task GetCardsByAccountId_StartLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.Start);
			var first = CreateC2();
			var second = CreateC1();
			using var table = CreateTable(first, second);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCardsByAccountId(5001L);

			// Assert
			Assert.Collection(Assert.IsType<List<CardEntity>>(actual),
				item => AssertEntity(first, item),
				item => AssertEntity(second, item));
			scope.AssertExecution(
				nameof(CardRepository.GetCardsByAccountId), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("AccountId", 5001L));
		}

		// UT-SV-CARDREPO-021
		[Fact]
		public async Task GetCardsByAccountId_EndLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var first = CreateC2();
			var second = CreateC1();
			using var table = CreateTable(first, second);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCardsByAccountId(5001L);

			// Assert
			Assert.Collection(Assert.IsType<List<CardEntity>>(actual),
				item => AssertEntity(first, item),
				item => AssertEntity(second, item));
			scope.AssertExecution(
				nameof(CardRepository.GetCardsByAccountId), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("AccountId", 5001L));
		}

		// UT-SV-CARDREPO-022
		[Fact]
		public async Task GetCardsByAccountId_EndLogThrows_PreservesOriginalDatabaseException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Reader, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.GetCardsByAccountId(5001L));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CardRepository.GetCardsByAccountId), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("AccountId", 5001L));
		}
		#endregion

		#region CountUsableCardsByAccountIdAndType

		// UT-SV-CARDREPO-023
		[Fact]
		public async Task CountUsableCardsByAccountIdAndType_ZeroCount_ReturnsZero()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false);
			scope.Connection.EnqueueScalar(0L);

			// Act
			var actual = await scope.Sut.CountUsableCardsByAccountIdAndType(5001L, CardType.Debit, (short)2027, (short)1);

			// Assert
			Assert.Equal(0, actual);
			scope.AssertExecution(
				nameof(CardRepository.CountUsableCardsByAccountIdAndType), FakeDbOperation.Scalar,
				LogOutcome.Completed,
				("AccountId", 5001L), ("CardType", 0), ("CurrentYear", (short)2027), ("CurrentMonth", (short)1), ("ActiveStatus", 0), ("BlockedStatus", 2));
		}

		// UT-SV-CARDREPO-024
		[Fact]
		public async Task CountUsableCardsByAccountIdAndType_OneCount_ReturnsOne()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueScalar(1L);

			// Act
			var actual = await scope.Sut.CountUsableCardsByAccountIdAndType(5001L, CardType.Debit, (short)2027, (short)1);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CardRepository.CountUsableCardsByAccountIdAndType), FakeDbOperation.Scalar,
				LogOutcome.Completed,
				("AccountId", 5001L), ("CardType", 0), ("CurrentYear", (short)2027), ("CurrentMonth", (short)1), ("ActiveStatus", 0), ("BlockedStatus", 2));
		}

		// UT-SV-CARDREPO-025
		[Fact]
		public async Task CountUsableCardsByAccountIdAndType_MultipleCount_ReturnsCount()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueScalar(2L);

			// Act
			var actual = await scope.Sut.CountUsableCardsByAccountIdAndType(5001L, CardType.ATM, (short)2027, (short)12);

			// Assert
			Assert.Equal(2, actual);
			scope.AssertExecution(
				nameof(CardRepository.CountUsableCardsByAccountIdAndType), FakeDbOperation.Scalar,
				LogOutcome.Completed,
				("AccountId", 5001L), ("CardType", 1), ("CurrentYear", (short)2027), ("CurrentMonth", (short)12), ("ActiveStatus", 0), ("BlockedStatus", 2));
		}

		// UT-SV-CARDREPO-026
		[Fact]
		public async Task CountUsableCardsByAccountIdAndType_NoScalarResult_ReturnsZero()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueScalar(null);

			// Act
			var actual = await scope.Sut.CountUsableCardsByAccountIdAndType(5001L, CardType.Debit, (short)2027, (short)1);

			// Assert
			Assert.Equal(0, actual);
			scope.AssertExecution(
				nameof(CardRepository.CountUsableCardsByAccountIdAndType), FakeDbOperation.Scalar,
				LogOutcome.Completed,
				("AccountId", 5001L), ("CardType", 0), ("CurrentYear", (short)2027), ("CurrentMonth", (short)1), ("ActiveStatus", 0), ("BlockedStatus", 2));
		}

		// UT-SV-CARDREPO-027
		[Fact]
		public async Task CountUsableCardsByAccountIdAndType_DatabaseThrows_PropagatesOriginalException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Scalar, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.CountUsableCardsByAccountIdAndType(5001L, CardType.Debit, (short)2027, (short)1));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CardRepository.CountUsableCardsByAccountIdAndType), FakeDbOperation.Scalar,
				LogOutcome.Failed,
				("AccountId", 5001L), ("CardType", 0), ("CurrentYear", (short)2027), ("CurrentMonth", (short)1), ("ActiveStatus", 0), ("BlockedStatus", 2));
		}

		// UT-SV-CARDREPO-028
		[Fact]
		public async Task CountUsableCardsByAccountIdAndType_StartLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.Start);
			scope.Connection.EnqueueScalar(1L);

			// Act
			var actual = await scope.Sut.CountUsableCardsByAccountIdAndType(5001L, CardType.Debit, (short)2027, (short)1);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CardRepository.CountUsableCardsByAccountIdAndType), FakeDbOperation.Scalar,
				LogOutcome.Completed,
				("AccountId", 5001L), ("CardType", 0), ("CurrentYear", (short)2027), ("CurrentMonth", (short)1), ("ActiveStatus", 0), ("BlockedStatus", 2));
		}

		// UT-SV-CARDREPO-029
		[Fact]
		public async Task CountUsableCardsByAccountIdAndType_EndLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			scope.Connection.EnqueueScalar(1L);

			// Act
			var actual = await scope.Sut.CountUsableCardsByAccountIdAndType(5001L, CardType.Debit, (short)2027, (short)1);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CardRepository.CountUsableCardsByAccountIdAndType), FakeDbOperation.Scalar,
				LogOutcome.Completed,
				("AccountId", 5001L), ("CardType", 0), ("CurrentYear", (short)2027), ("CurrentMonth", (short)1), ("ActiveStatus", 0), ("BlockedStatus", 2));
		}

		// UT-SV-CARDREPO-030
		[Fact]
		public async Task CountUsableCardsByAccountIdAndType_EndLogThrows_PreservesOriginalDatabaseException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Scalar, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.CountUsableCardsByAccountIdAndType(5001L, CardType.Debit, (short)2027, (short)1));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CardRepository.CountUsableCardsByAccountIdAndType), FakeDbOperation.Scalar,
				LogOutcome.Failed,
				("AccountId", 5001L), ("CardType", 0), ("CurrentYear", (short)2027), ("CurrentMonth", (short)1), ("ActiveStatus", 0), ("BlockedStatus", 2));
		}
		#endregion

		#region InsertNewCard

		// UT-SV-CARDREPO-031
		[Fact]
		public async Task InsertNewCard_PositiveId_ReturnsIdAndLogsCompleted()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var card = CreateI1();
			var expectedInput = CreateI1();
			scope.Connection.EnqueueScalar(9003L);

			// Act
			var actual = await scope.Sut.InsertNewCard(card);

			// Assert
			Assert.Equal(9003L, actual);
			AssertEntity(expectedInput, card);
			scope.AssertExecution(
				nameof(CardRepository.InsertNewCard), FakeDbOperation.Scalar,
				LogOutcome.Completed,
				InsertParameters(expectedInput));
		}

		// UT-SV-CARDREPO-032
		[Fact]
		public async Task InsertNewCard_NullableLockUntil_ReturnsIdAndLogsCompleted()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var card = CreateI2();
			var expectedInput = CreateI2();
			scope.Connection.EnqueueScalar(9003L);

			// Act
			var actual = await scope.Sut.InsertNewCard(card);

			// Assert
			Assert.Equal(9003L, actual);
			AssertEntity(expectedInput, card);
			scope.AssertExecution(
				nameof(CardRepository.InsertNewCard), FakeDbOperation.Scalar,
				LogOutcome.Completed,
				InsertParameters(expectedInput));
		}

		// UT-SV-CARDREPO-033
		[Fact]
		public async Task InsertNewCard_ZeroId_ReturnsZeroAndLogsFailed()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var card = CreateI1();
			var expectedInput = CreateI1();
			scope.Connection.EnqueueScalar(0L);

			// Act
			var actual = await scope.Sut.InsertNewCard(card);

			// Assert
			Assert.Equal(0L, actual);
			AssertEntity(expectedInput, card);
			scope.AssertExecution(
				nameof(CardRepository.InsertNewCard), FakeDbOperation.Scalar,
				LogOutcome.Failed,
				InsertParameters(expectedInput));
		}

		// UT-SV-CARDREPO-034
		[Fact]
		public async Task InsertNewCard_NegativeId_ReturnsNegativeIdAndLogsFailed()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var card = CreateI1();
			var expectedInput = CreateI1();
			scope.Connection.EnqueueScalar(-1L);

			// Act
			var actual = await scope.Sut.InsertNewCard(card);

			// Assert
			Assert.Equal(-1L, actual);
			AssertEntity(expectedInput, card);
			scope.AssertExecution(
				nameof(CardRepository.InsertNewCard), FakeDbOperation.Scalar,
				LogOutcome.Failed,
				InsertParameters(expectedInput));
		}

		// UT-SV-CARDREPO-035
		[Fact]
		public async Task InsertNewCard_NoScalarResult_ReturnsZeroAndLogsFailed()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var card = CreateI1();
			var expectedInput = CreateI1();
			scope.Connection.EnqueueScalar(null);

			// Act
			var actual = await scope.Sut.InsertNewCard(card);

			// Assert
			Assert.Equal(0L, actual);
			AssertEntity(expectedInput, card);
			scope.AssertExecution(
				nameof(CardRepository.InsertNewCard), FakeDbOperation.Scalar,
				LogOutcome.Failed,
				InsertParameters(expectedInput));
		}

		// UT-SV-CARDREPO-036
		[Fact]
		public async Task InsertNewCard_DatabaseThrows_PropagatesOriginalException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var card = CreateI1();
			var expectedInput = CreateI1();
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Scalar, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.InsertNewCard(card));

			// Assert
			Assert.Same(dbException, actual);
			AssertEntity(expectedInput, card);
			scope.AssertExecution(
				nameof(CardRepository.InsertNewCard), FakeDbOperation.Scalar,
				LogOutcome.Failed,
				InsertParameters(expectedInput));
		}

		// UT-SV-CARDREPO-037
		[Fact]
		public async Task InsertNewCard_StartLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.Start);
			var card = CreateI1();
			var expectedInput = CreateI1();
			scope.Connection.EnqueueScalar(9003L);

			// Act
			var actual = await scope.Sut.InsertNewCard(card);

			// Assert
			Assert.Equal(9003L, actual);
			AssertEntity(expectedInput, card);
			scope.AssertExecution(
				nameof(CardRepository.InsertNewCard), FakeDbOperation.Scalar,
				LogOutcome.Completed,
				InsertParameters(expectedInput));
		}

		// UT-SV-CARDREPO-038
		[Fact]
		public async Task InsertNewCard_EndLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var card = CreateI1();
			var expectedInput = CreateI1();
			scope.Connection.EnqueueScalar(9003L);

			// Act
			var actual = await scope.Sut.InsertNewCard(card);

			// Assert
			Assert.Equal(9003L, actual);
			AssertEntity(expectedInput, card);
			scope.AssertExecution(
				nameof(CardRepository.InsertNewCard), FakeDbOperation.Scalar,
				LogOutcome.Completed,
				InsertParameters(expectedInput));
		}

		// UT-SV-CARDREPO-039
		[Fact]
		public async Task InsertNewCard_EndLogThrows_PreservesOriginalDatabaseException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var card = CreateI1();
			var expectedInput = CreateI1();
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Scalar, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.InsertNewCard(card));

			// Assert
			Assert.Same(dbException, actual);
			AssertEntity(expectedInput, card);
			scope.AssertExecution(
				nameof(CardRepository.InsertNewCard), FakeDbOperation.Scalar,
				LogOutcome.Failed,
				InsertParameters(expectedInput));
		}
		#endregion

		#region UpdateCardPIN

		// UT-SV-CARDREPO-040
		[Fact]
		public async Task UpdateCardPIN_OneRow_ReturnsOneAndLogsCompleted()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.UpdateCardPIN(9001L, "TEST-PIN-HASH-NEW", D3);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CardRepository.UpdateCardPIN), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CardId", 9001L), ("PINHash", "TEST-PIN-HASH-NEW"), ("UpdatedAt", D3));
		}

		// UT-SV-CARDREPO-041
		[Fact]
		public async Task UpdateCardPIN_ZeroRows_ReturnsZeroAndLogsFailed()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(0);

			// Act
			var actual = await scope.Sut.UpdateCardPIN(9001L, "TEST-PIN-HASH-NEW", D3);

			// Assert
			Assert.Equal(0, actual);
			scope.AssertExecution(
				nameof(CardRepository.UpdateCardPIN), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CardId", 9001L), ("PINHash", "TEST-PIN-HASH-NEW"), ("UpdatedAt", D3));
		}

		// UT-SV-CARDREPO-042
		[Fact]
		public async Task UpdateCardPIN_MultipleRows_ReturnsCountAndLogsFailed()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(2);

			// Act
			var actual = await scope.Sut.UpdateCardPIN(9001L, "TEST-PIN-HASH-NEW", D3);

			// Assert
			Assert.Equal(2, actual);
			scope.AssertExecution(
				nameof(CardRepository.UpdateCardPIN), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CardId", 9001L), ("PINHash", "TEST-PIN-HASH-NEW"), ("UpdatedAt", D3));
		}

		// UT-SV-CARDREPO-043
		[Fact]
		public async Task UpdateCardPIN_DatabaseThrows_PropagatesOriginalException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.NonQuery, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.UpdateCardPIN(9001L, "TEST-PIN-HASH-NEW", D3));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CardRepository.UpdateCardPIN), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CardId", 9001L), ("PINHash", "TEST-PIN-HASH-NEW"), ("UpdatedAt", D3));
		}

		// UT-SV-CARDREPO-044
		[Fact]
		public async Task UpdateCardPIN_StartLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.Start);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.UpdateCardPIN(9001L, "TEST-PIN-HASH-NEW", D3);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CardRepository.UpdateCardPIN), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CardId", 9001L), ("PINHash", "TEST-PIN-HASH-NEW"), ("UpdatedAt", D3));
		}

		// UT-SV-CARDREPO-045
		[Fact]
		public async Task UpdateCardPIN_EndLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.UpdateCardPIN(9001L, "TEST-PIN-HASH-NEW", D3);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CardRepository.UpdateCardPIN), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CardId", 9001L), ("PINHash", "TEST-PIN-HASH-NEW"), ("UpdatedAt", D3));
		}

		// UT-SV-CARDREPO-046
		[Fact]
		public async Task UpdateCardPIN_EndLogThrows_PreservesOriginalDatabaseException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.NonQuery, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.UpdateCardPIN(9001L, "TEST-PIN-HASH-NEW", D3));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CardRepository.UpdateCardPIN), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CardId", 9001L), ("PINHash", "TEST-PIN-HASH-NEW"), ("UpdatedAt", D3));
		}
		#endregion

		#region UpdateCardStatusIfCurrentStatus

		// UT-SV-CARDREPO-047
		[Fact]
		public async Task UpdateCardStatusIfCurrentStatus_OneRow_ReturnsOneAndLogsCompleted()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.UpdateCardStatusIfCurrentStatus(9001L, CardStatus.Active, CardStatus.Blocked, D3);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CardRepository.UpdateCardStatusIfCurrentStatus), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CardId", 9001L), ("CurrentStatus", 0), ("NewStatus", 2), ("UpdatedAt", D3));
		}

		// UT-SV-CARDREPO-048
		[Fact]
		public async Task UpdateCardStatusIfCurrentStatus_ZeroRows_ReturnsZeroAndLogsRejected()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(0);

			// Act
			var actual = await scope.Sut.UpdateCardStatusIfCurrentStatus(9001L, CardStatus.Active, CardStatus.Blocked, D3);

			// Assert
			Assert.Equal(0, actual);
			scope.AssertExecution(
				nameof(CardRepository.UpdateCardStatusIfCurrentStatus), FakeDbOperation.NonQuery,
				LogOutcome.Rejected,
				("CardId", 9001L), ("CurrentStatus", 0), ("NewStatus", 2), ("UpdatedAt", D3));
		}

		// UT-SV-CARDREPO-049
		[Fact]
		public async Task UpdateCardStatusIfCurrentStatus_MultipleRows_ReturnsCountAndLogsFailed()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(2);

			// Act
			var actual = await scope.Sut.UpdateCardStatusIfCurrentStatus(9001L, CardStatus.Active, CardStatus.Blocked, D3);

			// Assert
			Assert.Equal(2, actual);
			scope.AssertExecution(
				nameof(CardRepository.UpdateCardStatusIfCurrentStatus), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CardId", 9001L), ("CurrentStatus", 0), ("NewStatus", 2), ("UpdatedAt", D3));
		}

		// UT-SV-CARDREPO-050
		[Fact]
		public async Task UpdateCardStatusIfCurrentStatus_DatabaseThrows_PropagatesOriginalException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.NonQuery, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.UpdateCardStatusIfCurrentStatus(9001L, CardStatus.Active, CardStatus.Blocked, D3));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CardRepository.UpdateCardStatusIfCurrentStatus), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CardId", 9001L), ("CurrentStatus", 0), ("NewStatus", 2), ("UpdatedAt", D3));
		}

		// UT-SV-CARDREPO-051
		[Fact]
		public async Task UpdateCardStatusIfCurrentStatus_StartLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.Start);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.UpdateCardStatusIfCurrentStatus(9001L, CardStatus.Active, CardStatus.Blocked, D3);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CardRepository.UpdateCardStatusIfCurrentStatus), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CardId", 9001L), ("CurrentStatus", 0), ("NewStatus", 2), ("UpdatedAt", D3));
		}

		// UT-SV-CARDREPO-052
		[Fact]
		public async Task UpdateCardStatusIfCurrentStatus_EndLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.UpdateCardStatusIfCurrentStatus(9001L, CardStatus.Active, CardStatus.Blocked, D3);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CardRepository.UpdateCardStatusIfCurrentStatus), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CardId", 9001L), ("CurrentStatus", 0), ("NewStatus", 2), ("UpdatedAt", D3));
		}

		// UT-SV-CARDREPO-053
		[Fact]
		public async Task UpdateCardStatusIfCurrentStatus_EndLogThrows_PreservesOriginalDatabaseException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.NonQuery, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.UpdateCardStatusIfCurrentStatus(9001L, CardStatus.Active, CardStatus.Blocked, D3));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CardRepository.UpdateCardStatusIfCurrentStatus), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CardId", 9001L), ("CurrentStatus", 0), ("NewStatus", 2), ("UpdatedAt", D3));
		}
		#endregion

		#region UpdatePINFailCount

		// UT-SV-CARDREPO-054
		[Fact]
		public async Task UpdatePINFailCount_LockUntilSpecified_ReturnsOneAndLogsCompleted()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.UpdatePINFailCount(9001L, (short)3, D2, D3);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CardRepository.UpdatePINFailCount), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CardId", 9001L), ("PINFailCount", (short)3), ("PINLockedUntil", D3), ("UpdatedAt", D2));
		}

		// UT-SV-CARDREPO-055
		[Fact]
		public async Task UpdatePINFailCount_ExplicitNullLockUntil_ReturnsOneAndLogsCompleted()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.UpdatePINFailCount(9001L, (short)0, D2, null);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CardRepository.UpdatePINFailCount), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CardId", 9001L), ("PINFailCount", (short)0), ("PINLockedUntil", DBNull.Value), ("UpdatedAt", D2));
		}

		// UT-SV-CARDREPO-056
		[Fact]
		public async Task UpdatePINFailCount_DefaultLockUntil_ReturnsOneAndLogsCompleted()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.UpdatePINFailCount(9001L, (short)1, D2);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CardRepository.UpdatePINFailCount), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CardId", 9001L), ("PINFailCount", (short)1), ("PINLockedUntil", DBNull.Value), ("UpdatedAt", D2));
		}

		// UT-SV-CARDREPO-057
		[Fact]
		public async Task UpdatePINFailCount_ZeroRows_ReturnsZeroAndLogsFailed()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(0);

			// Act
			var actual = await scope.Sut.UpdatePINFailCount(9001L, (short)3, D2, D3);

			// Assert
			Assert.Equal(0, actual);
			scope.AssertExecution(
				nameof(CardRepository.UpdatePINFailCount), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CardId", 9001L), ("PINFailCount", (short)3), ("PINLockedUntil", D3), ("UpdatedAt", D2));
		}

		// UT-SV-CARDREPO-058
		[Fact]
		public async Task UpdatePINFailCount_MultipleRows_ReturnsCountAndLogsFailed()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(2);

			// Act
			var actual = await scope.Sut.UpdatePINFailCount(9001L, (short)3, D2, D3);

			// Assert
			Assert.Equal(2, actual);
			scope.AssertExecution(
				nameof(CardRepository.UpdatePINFailCount), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CardId", 9001L), ("PINFailCount", (short)3), ("PINLockedUntil", D3), ("UpdatedAt", D2));
		}

		// UT-SV-CARDREPO-059
		[Fact]
		public async Task UpdatePINFailCount_DatabaseThrows_PropagatesOriginalException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.NonQuery, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.UpdatePINFailCount(9001L, (short)3, D2, D3));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CardRepository.UpdatePINFailCount), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CardId", 9001L), ("PINFailCount", (short)3), ("PINLockedUntil", D3), ("UpdatedAt", D2));
		}

		// UT-SV-CARDREPO-060
		[Fact]
		public async Task UpdatePINFailCount_StartLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.Start);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.UpdatePINFailCount(9001L, (short)3, D2, D3);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CardRepository.UpdatePINFailCount), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CardId", 9001L), ("PINFailCount", (short)3), ("PINLockedUntil", D3), ("UpdatedAt", D2));
		}

		// UT-SV-CARDREPO-061
		[Fact]
		public async Task UpdatePINFailCount_EndLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.UpdatePINFailCount(9001L, (short)3, D2, D3);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CardRepository.UpdatePINFailCount), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CardId", 9001L), ("PINFailCount", (short)3), ("PINLockedUntil", D3), ("UpdatedAt", D2));
		}

		// UT-SV-CARDREPO-062
		[Fact]
		public async Task UpdatePINFailCount_EndLogThrows_PreservesOriginalDatabaseException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.NonQuery, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.UpdatePINFailCount(9001L, (short)3, D2, D3));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CardRepository.UpdatePINFailCount), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CardId", 9001L), ("PINFailCount", (short)3), ("PINLockedUntil", D3), ("UpdatedAt", D2));
		}
		#endregion

		#region GetCardByIdForUpdate

		// UT-SV-CARDREPO-063
		[Fact]
		public async Task GetCardByIdForUpdate_SingleRow_ReturnsMappedEntity()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var expected = CreateC1();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCardByIdForUpdate(9001L);

			// Assert
			AssertEntity(expected, actual);
			scope.AssertExecution(
				nameof(CardRepository.GetCardByIdForUpdate), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("CardId", 9001L));
		}

		// UT-SV-CARDREPO-064
		[Fact]
		public async Task GetCardByIdForUpdate_NullableFields_ReturnsMappedEntity()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var expected = CreateC2();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCardByIdForUpdate(9002L);

			// Assert
			AssertEntity(expected, actual);
			scope.AssertExecution(
				nameof(CardRepository.GetCardByIdForUpdate), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("CardId", 9002L));
		}

		// UT-SV-CARDREPO-065
		[Fact]
		public async Task GetCardByIdForUpdate_NoRows_ReturnsNull()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			using var table = CreateTable();
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCardByIdForUpdate(9001L);

			// Assert
			Assert.Null(actual);
			scope.AssertExecution(
				nameof(CardRepository.GetCardByIdForUpdate), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("CardId", 9001L));
		}

		// UT-SV-CARDREPO-066
		[Fact]
		public async Task GetCardByIdForUpdate_MultipleRows_ThrowsInvalidOperationException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var expected = CreateC1();
			using var table = CreateTable(expected, expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await Assert.ThrowsAsync<InvalidOperationException>(
				() => scope.Sut.GetCardByIdForUpdate(9001L));

			// Assert
			Assert.IsType<InvalidOperationException>(actual);
			scope.AssertExecution(
				nameof(CardRepository.GetCardByIdForUpdate), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("CardId", 9001L));
		}

		// UT-SV-CARDREPO-067
		[Fact]
		public async Task GetCardByIdForUpdate_DatabaseThrows_PropagatesOriginalException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Reader, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.GetCardByIdForUpdate(9001L));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CardRepository.GetCardByIdForUpdate), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("CardId", 9001L));
		}

		// UT-SV-CARDREPO-068
		[Fact]
		public async Task GetCardByIdForUpdate_StartLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.Start);
			var expected = CreateC1();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCardByIdForUpdate(9001L);

			// Assert
			AssertEntity(expected, actual);
			scope.AssertExecution(
				nameof(CardRepository.GetCardByIdForUpdate), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("CardId", 9001L));
		}

		// UT-SV-CARDREPO-069
		[Fact]
		public async Task GetCardByIdForUpdate_EndLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var expected = CreateC1();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCardByIdForUpdate(9001L);

			// Assert
			AssertEntity(expected, actual);
			scope.AssertExecution(
				nameof(CardRepository.GetCardByIdForUpdate), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("CardId", 9001L));
		}

		// UT-SV-CARDREPO-070
		[Fact]
		public async Task GetCardByIdForUpdate_EndLogThrows_PreservesOriginalDatabaseException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Reader, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.GetCardByIdForUpdate(9001L));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CardRepository.GetCardByIdForUpdate), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("CardId", 9001L));
		}
		#endregion

		#region DeactivateCardForReplacement

		// UT-SV-CARDREPO-071
		[Fact]
		public async Task DeactivateCardForReplacement_OneRow_ReturnsOneAndLogsCompleted()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.DeactivateCardForReplacement(9001L, CardStatus.Blocked, 9003L, D3);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CardRepository.DeactivateCardForReplacement), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CardId", 9001L), ("CurrentStatus", 2), ("InactiveStatus", 1), ("NewCardId", 9003L), ("DeactivatedAt", D3), ("UpdatedAt", D3));
		}

		// UT-SV-CARDREPO-072
		[Fact]
		public async Task DeactivateCardForReplacement_ZeroRows_ReturnsZeroAndLogsRejected()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(0);

			// Act
			var actual = await scope.Sut.DeactivateCardForReplacement(9001L, CardStatus.Blocked, 9003L, D3);

			// Assert
			Assert.Equal(0, actual);
			scope.AssertExecution(
				nameof(CardRepository.DeactivateCardForReplacement), FakeDbOperation.NonQuery,
				LogOutcome.Rejected,
				("CardId", 9001L), ("CurrentStatus", 2), ("InactiveStatus", 1), ("NewCardId", 9003L), ("DeactivatedAt", D3), ("UpdatedAt", D3));
		}

		// UT-SV-CARDREPO-073
		[Fact]
		public async Task DeactivateCardForReplacement_MultipleRows_ReturnsCountAndLogsFailed()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(2);

			// Act
			var actual = await scope.Sut.DeactivateCardForReplacement(9001L, CardStatus.Blocked, 9003L, D3);

			// Assert
			Assert.Equal(2, actual);
			scope.AssertExecution(
				nameof(CardRepository.DeactivateCardForReplacement), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CardId", 9001L), ("CurrentStatus", 2), ("InactiveStatus", 1), ("NewCardId", 9003L), ("DeactivatedAt", D3), ("UpdatedAt", D3));
		}

		// UT-SV-CARDREPO-074
		[Fact]
		public async Task DeactivateCardForReplacement_DatabaseThrows_PropagatesOriginalException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.NonQuery, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.DeactivateCardForReplacement(9001L, CardStatus.Blocked, 9003L, D3));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CardRepository.DeactivateCardForReplacement), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CardId", 9001L), ("CurrentStatus", 2), ("InactiveStatus", 1), ("NewCardId", 9003L), ("DeactivatedAt", D3), ("UpdatedAt", D3));
		}

		// UT-SV-CARDREPO-075
		[Fact]
		public async Task DeactivateCardForReplacement_StartLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.Start);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.DeactivateCardForReplacement(9001L, CardStatus.Blocked, 9003L, D3);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CardRepository.DeactivateCardForReplacement), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CardId", 9001L), ("CurrentStatus", 2), ("InactiveStatus", 1), ("NewCardId", 9003L), ("DeactivatedAt", D3), ("UpdatedAt", D3));
		}

		// UT-SV-CARDREPO-076
		[Fact]
		public async Task DeactivateCardForReplacement_EndLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.DeactivateCardForReplacement(9001L, CardStatus.Blocked, 9003L, D3);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CardRepository.DeactivateCardForReplacement), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CardId", 9001L), ("CurrentStatus", 2), ("InactiveStatus", 1), ("NewCardId", 9003L), ("DeactivatedAt", D3), ("UpdatedAt", D3));
		}

		// UT-SV-CARDREPO-077
		[Fact]
		public async Task DeactivateCardForReplacement_EndLogThrows_PreservesOriginalDatabaseException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.NonQuery, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.DeactivateCardForReplacement(9001L, CardStatus.Blocked, 9003L, D3));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CardRepository.DeactivateCardForReplacement), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CardId", 9001L), ("CurrentStatus", 2), ("InactiveStatus", 1), ("NewCardId", 9003L), ("DeactivatedAt", D3), ("UpdatedAt", D3));
		}
		#endregion

		#region DataAccess

		// UT-SV-CARDREPO-078
		[Fact]
		public async Task DataAccess_Reassigned_UsesNewConnectionAndTransaction()
		{
			// Arrange
			var originalConnection = new FakeDbConnection();
			var originalDataAccess = RepositoryTestHelper.CreateDataAccessMock(originalConnection);
			var scope = new RepositoryTestScope(useTransaction: true);
			ICardRepository sut = new CardRepository(originalDataAccess.Object, scope.Logger.Object);
			var expected = CreateC1();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			sut.DataAccess = scope.DataAccess.Object;
			var actual = await sut.GetCardById(9001L);

			// Assert
			AssertEntity(expected, actual);
			Assert.Empty(originalConnection.Executions);
			Assert.Equal(0, originalConnection.PendingCount);
			Assert.Equal(0, originalConnection.OpenCount);
			Assert.Equal(0, originalConnection.CloseCount);
			originalDataAccess.VerifyNoOtherCalls();
			scope.AssertExecution(
				nameof(CardRepository.GetCardById), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("CardId", 9001L));
		}
		#endregion

		#endregion

		#region 共通テストデータ（仕様書 3.2 / 3.3）

		private static CardEntity CreateC1()
		{
			return new CardEntity
			{
				CardId = 9001L,
				AccountId = 5001L,
				CardNumber = "TEST-CARD-001",
				ExpiryYear = 2029,
				ExpiryMonth = 12,
				PINHash = "TEST-PIN-HASH-001",
				PINFailCount = 0,
				PINLockedUntil = null,
				CardType = CardType.Debit,
				Status = CardStatus.Active,
				DeactivatedAt = null,
				ReplacedBy = null,
				CreatedAt = D1,
				UpdatedAt = D2
			};
		}

		private static CardEntity CreateC2()
		{
			return new CardEntity
			{
				CardId = 9002L,
				AccountId = 5001L,
				CardNumber = "TEST-CARD-002",
				ExpiryYear = 2030,
				ExpiryMonth = 1,
				PINHash = "TEST-PIN-HASH-002",
				PINFailCount = 3,
				PINLockedUntil = D3,
				CardType = CardType.ATM,
				Status = CardStatus.Inactive,
				DeactivatedAt = D3,
				ReplacedBy = 9003L,
				CreatedAt = D2,
				UpdatedAt = D3
			};
		}

		private static CardEntity CreateI1()
		{
			return new CardEntity
			{
				CardId = 0L,
				AccountId = 5001L,
				CardNumber = "TEST-CARD-003",
				ExpiryYear = 2030,
				ExpiryMonth = 12,
				PINHash = "TEST-PIN-HASH-003",
				PINFailCount = 3,
				PINLockedUntil = D3,
				CardType = CardType.Debit,
				Status = CardStatus.Active,
				DeactivatedAt = null,
				ReplacedBy = null,
				CreatedAt = D1,
				UpdatedAt = D2
			};
		}

		private static CardEntity CreateI2()
		{
			return new CardEntity
			{
				CardId = 0L,
				AccountId = 5001L,
				CardNumber = "TEST-CARD-004",
				ExpiryYear = 2030,
				ExpiryMonth = 12,
				PINHash = "TEST-PIN-HASH-003",
				PINFailCount = 0,
				PINLockedUntil = null,
				CardType = CardType.ATM,
				Status = CardStatus.Active,
				DeactivatedAt = null,
				ReplacedBy = null,
				CreatedAt = D1,
				UpdatedAt = D2
			};
		}

		// 采用 CLR 属性名作为列名，真实 PostgreSQL 列名及类型映射由结合测试确认。
		private static DataTable CreateTable(params CardEntity[] rows)
		{
			var table = new DataTable();
			table.Columns.Add(nameof(CardEntity.CardId), typeof(long));
			table.Columns.Add(nameof(CardEntity.AccountId), typeof(long));
			table.Columns.Add(nameof(CardEntity.CardNumber), typeof(string));
			table.Columns.Add(nameof(CardEntity.ExpiryYear), typeof(short));
			table.Columns.Add(nameof(CardEntity.ExpiryMonth), typeof(short));
			table.Columns.Add(nameof(CardEntity.PINHash), typeof(string));
			table.Columns.Add(nameof(CardEntity.PINFailCount), typeof(short));
			table.Columns.Add(nameof(CardEntity.PINLockedUntil), typeof(DateTime))
				.DateTimeMode = DataSetDateTime.Utc;
			table.Columns.Add(nameof(CardEntity.CardType), typeof(int));
			table.Columns.Add(nameof(CardEntity.Status), typeof(int));
			table.Columns.Add(nameof(CardEntity.DeactivatedAt), typeof(DateTime))
				.DateTimeMode = DataSetDateTime.Utc;
			table.Columns.Add(nameof(CardEntity.ReplacedBy), typeof(long));
			table.Columns.Add(nameof(CardEntity.CreatedAt), typeof(DateTime))
				.DateTimeMode = DataSetDateTime.Utc;
			table.Columns.Add(nameof(CardEntity.UpdatedAt), typeof(DateTime))
				.DateTimeMode = DataSetDateTime.Utc;

			foreach (var row in rows)
			{
				table.Rows.Add(
					row.CardId,
					row.AccountId,
					row.CardNumber,
					row.ExpiryYear,
					row.ExpiryMonth,
					row.PINHash,
					row.PINFailCount,
					DbValue(row.PINLockedUntil),
					(int)row.CardType,
					(int)row.Status,
					DbValue(row.DeactivatedAt),
					DbValue(row.ReplacedBy),
					row.CreatedAt,
					row.UpdatedAt);
			}

			return table;
		}

		private static object DbValue(object? value)
		{
			return value ?? DBNull.Value;
		}

		private static (string Name, object? Value)[] InsertParameters(CardEntity expected)
		{
			return new (string Name, object? Value)[]
			{
				("AccountId", expected.AccountId),
				("CardNumber", expected.CardNumber),
				("ExpiryYear", expected.ExpiryYear),
				("ExpiryMonth", expected.ExpiryMonth),
				("PINHash", expected.PINHash),
				("PINFailCount", expected.PINFailCount),
				("PINLockedUntil", DbValue(expected.PINLockedUntil)),
				("CardType", (int)expected.CardType),
				("Status", (int)expected.Status),
				("CreatedAt", expected.CreatedAt),
				("UpdatedAt", expected.UpdatedAt)
			};
		}

		#endregion

		#region 共通 Assert

		/// <summary>
		/// 验证实体映射或注册输入未被修改（全14属性及日期 Kind）。
		/// </summary>
		private static void AssertEntity(CardEntity expected, CardEntity? actual)
		{
			Assert.NotNull(actual);
			Assert.Equal(expected.CardId, actual.CardId);
			Assert.Equal(expected.AccountId, actual.AccountId);
			Assert.Equal(expected.CardNumber, actual.CardNumber);
			Assert.Equal(expected.ExpiryYear, actual.ExpiryYear);
			Assert.Equal(expected.ExpiryMonth, actual.ExpiryMonth);
			Assert.Equal(expected.PINHash, actual.PINHash);
			Assert.Equal(expected.PINFailCount, actual.PINFailCount);
			Assert.Equal(expected.PINLockedUntil, actual.PINLockedUntil);
			Assert.Equal(expected.PINLockedUntil?.Kind, actual.PINLockedUntil?.Kind);
			Assert.Equal(expected.CardType, actual.CardType);
			Assert.Equal(expected.Status, actual.Status);
			Assert.Equal(expected.DeactivatedAt, actual.DeactivatedAt);
			Assert.Equal(expected.DeactivatedAt?.Kind, actual.DeactivatedAt?.Kind);
			Assert.Equal(expected.ReplacedBy, actual.ReplacedBy);
			Assert.Equal(expected.CreatedAt, actual.CreatedAt);
			Assert.Equal(expected.CreatedAt.Kind, actual.CreatedAt.Kind);
			Assert.Equal(expected.UpdatedAt, actual.UpdatedAt);
			Assert.Equal(expected.UpdatedAt.Kind, actual.UpdatedAt.Kind);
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
			public Mock<ILogger<CardRepository>> Logger { get; }
			public CardRepository Sut { get; }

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
				Logger = RepositoryTestHelper.CreateLoggerMock<CardRepository>();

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

				Sut = new CardRepository(DataAccess.Object, Logger.Object);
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
				var sqlName = operation == nameof(CardRepository.UpdatePINFailCount)
					? "UpdateCardPINFailCount"
					: operation;
				Assert.Equal(dbOperation, execution.Operation);
				Assert.Equal(
					RepositoryTestHelper.ReadSql("Card", sqlName),
					execution.CommandText);
				Assert.Equal(CommandType.Text, execution.CommandType);

				// 除了与真实 SQL 内容比较，独立确认关键 SQL 文面（不验证实际数据库执行）。
				AssertSqlContract(operation, execution.CommandText);
				Assert.Equal(0, Connection.PendingCount);
				Assert.Equal(0, Connection.OpenCount);
				Assert.Equal(0, Connection.CloseCount);

				// A-02：参数名称和值全部一致，且无遗漏或多余参数。
				Assert.Equal(expectedParameters.Length, execution.Parameters.Count);
				foreach (var expected in expectedParameters)
				{
					var parameter = Assert.Single(
						execution.Parameters, p => p.Name == expected.Name);
					Assert.Equal(expected.Value, parameter.Value);
					Assert.Equal(expected.Value?.GetType(), parameter.Value?.GetType());
					if (expected.Value is DateTime expectedDate)
					{
						var actualDate = Assert.IsType<DateTime>(parameter.Value);
						Assert.Equal(expectedDate.Kind, actualDate.Kind);
					}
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

			private static void AssertSqlContract(string operation, string sql)
			{
				switch (operation)
				{
					case nameof(CardRepository.DeactivateAllCards):
						Assert.Matches(@"(?i)\baccount_id\s*=\s*@AccountId\b", sql);
						Assert.Matches(@"(?i)\bcard_status\s*<>\s*@Status\b", sql);
						Assert.Matches(@"(?i)\bcard_status\s*=\s*@Status\b", sql);
						Assert.Matches(@"(?i)\bdeactivated_at\s*=\s*COALESCE\s*\(\s*deactivated_at\s*,\s*@DeactivatedAt\s*\)", sql);
						Assert.Matches(@"(?i)\bupdate_at\s*=\s*@UpdatedAt\b", sql);
						break;
					case nameof(CardRepository.GetCardById):
						Assert.Matches(@"(?i)\bcard_id\s*=\s*@CardId\b", sql);
						Assert.Matches(@"(?i)\bcard_status\s+AS\s+""Status""", sql);
						Assert.Matches(@"(?i)\bcreate_at\s+AS\s+""CreatedAt""", sql);
						Assert.Matches(@"(?i)\bupdate_at\s+AS\s+""UpdatedAt""", sql);
						Assert.DoesNotMatch(@"(?i)\bFOR\s+UPDATE\b", sql);
						break;
					case nameof(CardRepository.GetCardByIdForUpdate):
						Assert.Matches(@"(?i)\bcard_id\s*=\s*@CardId\b", sql);
						Assert.Matches(@"(?i)\bFOR\s+UPDATE\b", sql);
						Assert.Matches(@"(?i)\bcard_status\s+AS\s+""Status""", sql);
						Assert.Matches(@"(?i)\bcreate_at\s+AS\s+""CreatedAt""", sql);
						Assert.Matches(@"(?i)\bupdate_at\s+AS\s+""UpdatedAt""", sql);
						break;
					case nameof(CardRepository.GetCardsByAccountId):
						Assert.Matches(@"(?i)\baccount_id\s*=\s*@AccountId\b", sql);
						Assert.Matches(@"(?i)\bORDER\s+BY\s+create_at\s+DESC\s*,\s*card_id\s+DESC\b", sql);
						Assert.Matches(@"(?i)\bcard_status\s+AS\s+""Status""", sql);
						Assert.Matches(@"(?i)\bcreate_at\s+AS\s+""CreatedAt""", sql);
						Assert.Matches(@"(?i)\bupdate_at\s+AS\s+""UpdatedAt""", sql);
						Assert.DoesNotMatch(@"(?i)\bFOR\s+UPDATE\b", sql);
						break;
					case nameof(CardRepository.CountUsableCardsByAccountIdAndType):
						Assert.Matches(@"(?i)\bSELECT\s+COUNT\s*\(\s*\*\s*\)", sql);
						Assert.Matches(@"(?i)\baccount_id\s*=\s*@AccountId\b", sql);
						Assert.Matches(@"(?i)\bcard_type\s*=\s*@CardType\b", sql);
						Assert.Matches(@"(?i)\bcard_status\s+IN\s*\(\s*@ActiveStatus\s*,\s*@BlockedStatus\s*\)", sql);
						Assert.Matches(@"(?i)\(\s*expiry_year\s*>\s*@CurrentYear\s+OR\s*\(\s*expiry_year\s*=\s*@CurrentYear\s+AND\s+expiry_month\s*>=\s*@CurrentMonth\s*\)\s*\)", sql);
						break;
					case nameof(CardRepository.InsertNewCard):
						Assert.Matches(@"(?i)\bINSERT\s+INTO\s+""Cards""\s*\(\s*account_id\s*,\s*card_number\s*,\s*expiry_year\s*,\s*expiry_month\s*,\s*pin_hash\s*,\s*pin_fail_count\s*,\s*pin_locked_until\s*,\s*card_type\s*,\s*card_status\s*,\s*create_at\s*,\s*update_at\s*\)", sql);
						Assert.Matches(@"(?i)\bVALUES\s*\(\s*@AccountId\s*,\s*@CardNumber\s*,\s*@ExpiryYear\s*,\s*@ExpiryMonth\s*,\s*@PINHash\s*,\s*@PINFailCount\s*,\s*@PINLockedUntil\s*,\s*@CardType\s*,\s*@Status\s*,\s*@CreatedAt\s*,\s*@UpdatedAt\s*\)", sql);
						Assert.Matches(@"(?i)\bRETURNING\s+card_id\b", sql);
						break;
					case nameof(CardRepository.UpdateCardPIN):
						Assert.Matches(@"(?i)\bpin_hash\s*=\s*@PINHash\b", sql);
						Assert.Matches(@"(?i)\bupdate_at\s*=\s*@UpdatedAt\b", sql);
						Assert.Matches(@"(?i)\bcard_id\s*=\s*@CardId\b", sql);
						break;
					case nameof(CardRepository.UpdateCardStatusIfCurrentStatus):
						Assert.Matches(@"(?i)\bcard_status\s*=\s*@NewStatus\b", sql);
						Assert.Matches(@"(?i)\bupdate_at\s*=\s*@UpdatedAt\b", sql);
						Assert.Matches(@"(?i)\bcard_id\s*=\s*@CardId\b", sql);
						Assert.Matches(@"(?i)\bcard_status\s*=\s*@CurrentStatus\b", sql);
						break;
					case nameof(CardRepository.UpdatePINFailCount):
						Assert.Matches(@"(?i)\bpin_fail_count\s*=\s*@PINFailCount\b", sql);
						Assert.Matches(@"(?i)\bpin_locked_until\s*=\s*@PINLockedUntil\b", sql);
						Assert.Matches(@"(?i)\bupdate_at\s*=\s*@UpdatedAt\b", sql);
						Assert.Matches(@"(?i)\bcard_id\s*=\s*@CardId\b", sql);
						break;
					case nameof(CardRepository.DeactivateCardForReplacement):
						Assert.Matches(@"(?i)\bcard_status\s*=\s*@InactiveStatus\b", sql);
						Assert.Matches(@"(?i)\bcard_status\s*=\s*@CurrentStatus\b", sql);
						Assert.Matches(@"(?i)\bcard_id\s*=\s*@CardId\b", sql);
						Assert.Matches(@"(?i)\breplaced_by\s*=\s*@NewCardId\b", sql);
						Assert.Matches(@"(?i)\breplaced_by\s+IS\s+NULL\b", sql);
						Assert.Matches(@"(?i)\bdeactivated_at\s+IS\s+NULL\b", sql);
						Assert.Matches(@"(?i)\bdeactivated_at\s*=\s*@DeactivatedAt\b", sql);
						Assert.Matches(@"(?i)\bupdate_at\s*=\s*@UpdatedAt\b", sql);
						break;
					default:
						throw new ArgumentOutOfRangeException(nameof(operation), operation, "Unknown Repository operation.");
				}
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