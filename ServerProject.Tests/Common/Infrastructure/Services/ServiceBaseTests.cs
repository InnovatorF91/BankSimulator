using Microsoft.Extensions.Logging;
using Moq;
using Npgsql;
using ServerProject.Common;
using ShareProject.Common;
using System.Collections.Concurrent;
using System.Data;
using System.Data.Common;
using System.Runtime.CompilerServices;

namespace ServerProject.Tests.Common.Infrastructure.Services
{
	public class ServiceBaseTests
	{
		private const string QueryName = "UT query";
		private const string WriteName = "UT write";
		private const string DefaultQueryName = "DB operation";
		private const string DefaultWriteName = "DB transaction";
		private const string RollbackTemplate = "Database transaction rollback failed. Operation={Operation}";
		private const string DisposeTemplate = "Database access disposal failed. Operation={Operation}";
		private const string DataAccessCleanupTemplate =
			"Database resource cleanup failed. Component={Component} Operation={Operation} Resource={Resource}";

		private const string FactoryCall = "Factory.GetConnection";
		private const string OpenCall = "Connection.Open";
		private const string BeginCall = "Connection.BeginTransaction(ReadCommitted)";
		private const string ConnectionDisposeCall = "Connection.Dispose";
		private const string TransactionDisposeCall = "Transaction.Dispose";
		private const string ActionCall = "Action";
		private const string CommitCall = "Commit";
		private const string RollbackCall = "Rollback";
		private const string DisposeCall = "Dispose";
		private const string LogCall = "Logger.Log";

		private static readonly TimeSpan WaitLimit = TimeSpan.FromSeconds(10);

		// 各 Fact は仕様書のテストケース ID と1対1で対応する。

		// UT-SV-SERVICEBASE-001
		[Fact]
		public void Constructor_ValidDependencies_UsesProvidedFactoryAndLogger()
		{
			// Arrange / Act
			var f = new Fixture();

			// Assert
			Assert.Same(f.Factory.Object, f.Sut.ConnectionFactory);
			f.AssertCalls();
			f.AssertLogs();
		}

		// UT-SV-SERVICEBASE-002
		[Fact]
		public void Constructor_NullFactory_ThrowsArgumentNullException()
		{
			// Arrange
			var f = new Fixture();

			// Act / Assert
			var actual = Assert.Throws<ArgumentNullException>(
				() => new ExposedServiceBase(null!, f.Logger));
			Assert.Equal("connectionFactory", actual.ParamName);
			f.AssertCalls();
			f.AssertLogs();
		}

		// UT-SV-SERVICEBASE-003
		[Fact]
		public void Constructor_NullLogger_ThrowsArgumentNullException()
		{
			// Arrange
			var f = new Fixture();

			// Act / Assert
			var actual = Assert.Throws<ArgumentNullException>(
				() => new ExposedServiceBase(f.Factory.Object, null!));
			Assert.Equal("rollbackLogger", actual.ParamName);
			f.AssertCalls();
			f.AssertLogs();
		}

		// UT-SV-SERVICEBASE-004
		[Fact]
		public Task CreateConnectionAsync_Default_CreatesNonTransactionalDataAccess() =>
			AssertBaseCreationAsync(null);

		// UT-SV-SERVICEBASE-005
		[Fact]
		public Task CreateConnectionAsync_False_CreatesNonTransactionalDataAccess() =>
			AssertBaseCreationAsync(false);

		// UT-SV-SERVICEBASE-006
		[Fact]
		public Task CreateConnectionAsync_True_CreatesTransactionalDataAccess() =>
			AssertBaseCreationAsync(true);

		// UT-SV-SERVICEBASE-007
		[Fact]
		public async Task CreateConnectionAsync_ConnectionCleanupFails_UsesProvidedLogger()
		{
			// Arrange
			var f = new Fixture();
			var failure = new InvalidOperationException("disposal failure");
			f.SetupFactory();
			f.SetupOpen();
			f.SetupConnectionDispose(failure);

			// Act
			var da = await f.Sut.CreateBaseAsync();
			try
			{
				Assert.IsType<global::ServerProject.Common.DataAccess>(da);
				Assert.Same(f.Connection.Object, da.DbConnection);
				Assert.False(da.UseTransaction);
				Assert.Null(da.DbTransaction);
				f.AssertCalls(FactoryCall, OpenCall);
				f.AssertLogs();
			}
			finally
			{
				da.Dispose();
			}

			// Assert
			f.AssertCalls(FactoryCall, OpenCall, ConnectionDisposeCall, LogCall);
			f.AssertLogs(new ExpectedLog(failure, "Dispose", DataAccessCleanupTemplate, "Connection"));
		}

		// UT-SV-SERVICEBASE-008
		[Fact]
		public async Task CreateConnectionAsync_FactoryThrows_PropagatesOriginal()
		{
			var f = new Fixture();
			var failure = new InvalidOperationException("factory failure");
			f.SetupFactory(failure);

			var actual = await Record.ExceptionAsync(async () =>
			{
				await f.Sut.CreateBaseAsync();
			});

			Assert.Same(failure, actual);
			f.AssertCalls(FactoryCall);
			f.AssertLogs();
		}

		// UT-SV-SERVICEBASE-009
		[Fact]
		public async Task CreateConnectionAsync_OpenFails_PropagatesOriginal()
		{
			var f = new Fixture();
			var failure = new TestDbException("Open failed.");
			f.SetupFactory();
			f.SetupOpen(failure);
			f.SetupConnectionDispose();

			var actual = await Record.ExceptionAsync(async () =>
			{
				await f.Sut.CreateBaseAsync(false);
			});

			Assert.Same(failure, actual);
			f.AssertCalls(FactoryCall, OpenCall, ConnectionDisposeCall);
			f.AssertLogs();
		}

		// UT-SV-SERVICEBASE-010
		[Fact]
		public async Task CreateConnectionAsync_BeginTransactionFails_PropagatesOriginal()
		{
			var f = new Fixture();
			var failure = new TestDbException("BeginTransaction failed.");
			f.SetupFactory();
			f.SetupOpen();
			f.SetupBegin(failure);
			f.SetupConnectionDispose();

			var actual = await Record.ExceptionAsync(async () =>
			{
				await f.Sut.CreateBaseAsync(true);
			});

			Assert.Same(failure, actual);
			f.AssertCalls(FactoryCall, OpenCall, BeginCall, ConnectionDisposeCall);
			f.AssertLogs();
		}

		// UT-SV-SERVICEBASE-011
		[Fact]
		public Task ExecuteDbAsync_ActionCompletes_ReturnsResultAndDisposes() =>
			AssertAwaitsActionAsync(transaction: false);

		// UT-SV-SERVICEBASE-012
		[Fact]
		public Task ExecuteDbAsync_ActionDbFailure_TranslatesException() =>
			AssertFailureAsync(false, FailurePhase.Action, NewFailure(FailureKind.Db), ExpectedKind.Db, QueryName);

		// UT-SV-SERVICEBASE-013
		[Fact]
		public Task ExecuteDbAsync_ActionTimeoutFailure_TranslatesException() =>
			AssertFailureAsync(false, FailurePhase.Action, NewFailure(FailureKind.Timeout), ExpectedKind.Timeout, QueryName);

		// UT-SV-SERVICEBASE-014
		[Fact]
		public Task ExecuteDbAsync_ActionOtherFailure_PropagatesOriginal() =>
			AssertFailureAsync(false, FailurePhase.Action, NewFailure(FailureKind.Other), ExpectedKind.Other, QueryName);

		// UT-SV-SERVICEBASE-015
		[Fact]
		public Task ExecuteDbAsync_ActionCancellationFailure_PropagatesOriginal() =>
			AssertFailureAsync(false, FailurePhase.Action, NewFailure(FailureKind.Cancellation), ExpectedKind.Cancellation, QueryName);

		// UT-SV-SERVICEBASE-016
		[Fact]
		public Task ExecuteDbAsync_CreationDbFailure_TranslatesException() =>
			AssertFailureAsync(false, FailurePhase.Creation, NewFailure(FailureKind.Db), ExpectedKind.Db, null);

		// UT-SV-SERVICEBASE-017
		[Fact]
		public Task ExecuteDbAsync_CreationTimeoutFailure_TranslatesException() =>
			AssertFailureAsync(false, FailurePhase.Creation, NewFailure(FailureKind.Timeout), ExpectedKind.Timeout, null);

		// UT-SV-SERVICEBASE-018
		[Fact]
		public Task ExecuteDbAsync_CreationOtherFailure_PropagatesOriginal() =>
			AssertFailureAsync(false, FailurePhase.Creation, NewFailure(FailureKind.Other), ExpectedKind.Other, null);

		// UT-SV-SERVICEBASE-019
		[Fact]
		public Task ExecuteDbAsync_CreationCancellationFailure_PropagatesOriginal() =>
			AssertFailureAsync(false, FailurePhase.Creation, NewFailure(FailureKind.Cancellation), ExpectedKind.Cancellation, null);

		// UT-SV-SERVICEBASE-020
		[Fact]
		public Task ExecuteDbAsync_PostgresDeadlock_TranslatesToGenericDbException() =>
			AssertFailureAsync(false, FailurePhase.Action, NewFailure(FailureKind.Deadlock), ExpectedKind.Db, QueryName);

		// UT-SV-SERVICEBASE-021
		[Fact]
		public Task ExecuteDbAsync_VoidAction_SucceedsAndDisposes() =>
			AssertVoidAsync(transaction: false, failure: null, operation: null);

		// UT-SV-SERVICEBASE-022
		[Fact]
		public Task ExecuteDbAsync_VoidActionDbFailure_TranslatesWithCustomName() =>
			AssertVoidAsync(transaction: false, failure: NewFailure(FailureKind.Db), operation: QueryName);

		// UT-SV-SERVICEBASE-023
		[Fact]
		public Task ExecuteInTxAsync_ActionCompletes_CommitsThenReturnsResult() =>
			AssertAwaitsActionAsync(transaction: true);

		// UT-SV-SERVICEBASE-024
		[Fact]
		public Task ExecuteInTxAsync_VoidAction_CommitsAndDisposes() =>
			AssertVoidAsync(transaction: true, failure: null, operation: null);

		// UT-SV-SERVICEBASE-025
		[Fact]
		public Task ExecuteInTxAsync_VoidActionTimeout_RollsBackAndTranslates() =>
			AssertVoidAsync(transaction: true, failure: NewFailure(FailureKind.Timeout), operation: WriteName);

		// UT-SV-SERVICEBASE-026
		[Fact]
		public Task ExecuteInTxAsync_ActionDeadlockFailure_TranslatesException() =>
			AssertFailureAsync(true, FailurePhase.Action, NewFailure(FailureKind.Deadlock), ExpectedKind.Deadlock, WriteName);

		// UT-SV-SERVICEBASE-027
		[Fact]
		public Task ExecuteInTxAsync_ActionCardFailure_TranslatesException() =>
			AssertFailureAsync(true, FailurePhase.Action, NewFailure(FailureKind.Card), ExpectedKind.Card, WriteName);

		// UT-SV-SERVICEBASE-028
		[Fact]
		public Task ExecuteInTxAsync_ActionEmailFailure_TranslatesException() =>
			AssertFailureAsync(true, FailurePhase.Action, NewFailure(FailureKind.Email), ExpectedKind.Customer, WriteName);

		// UT-SV-SERVICEBASE-029
		[Fact]
		public Task ExecuteInTxAsync_ActionPhoneFailure_TranslatesException() =>
			AssertFailureAsync(true, FailurePhase.Action, NewFailure(FailureKind.Phone), ExpectedKind.Customer, WriteName);

		// UT-SV-SERVICEBASE-030
		[Fact]
		public Task ExecuteInTxAsync_ActionDbFailure_TranslatesException() =>
			AssertFailureAsync(true, FailurePhase.Action, NewFailure(FailureKind.Db), ExpectedKind.Db, WriteName);

		// UT-SV-SERVICEBASE-031
		[Fact]
		public Task ExecuteInTxAsync_ActionTimeoutFailure_TranslatesException() =>
			AssertFailureAsync(true, FailurePhase.Action, NewFailure(FailureKind.Timeout), ExpectedKind.Timeout, WriteName);

		// UT-SV-SERVICEBASE-032
		[Fact]
		public Task ExecuteInTxAsync_ActionOtherFailure_PropagatesOriginal() =>
			AssertFailureAsync(true, FailurePhase.Action, NewFailure(FailureKind.Other), ExpectedKind.Other, WriteName);

		// UT-SV-SERVICEBASE-033
		[Fact]
		public Task ExecuteInTxAsync_ActionCancellationFailure_PropagatesOriginal() =>
			AssertFailureAsync(true, FailurePhase.Action, NewFailure(FailureKind.Cancellation), ExpectedKind.Cancellation, WriteName);

		// UT-SV-SERVICEBASE-034
		[Fact]
		public Task ExecuteInTxAsync_CreationDeadlockFailure_TranslatesException() =>
			AssertFailureAsync(true, FailurePhase.Creation, NewFailure(FailureKind.Deadlock), ExpectedKind.Deadlock, null);

		// UT-SV-SERVICEBASE-035
		[Fact]
		public Task ExecuteInTxAsync_CreationCardFailure_TranslatesException() =>
			AssertFailureAsync(true, FailurePhase.Creation, NewFailure(FailureKind.Card), ExpectedKind.Card, null);

		// UT-SV-SERVICEBASE-036
		[Fact]
		public Task ExecuteInTxAsync_CreationEmailFailure_TranslatesException() =>
			AssertFailureAsync(true, FailurePhase.Creation, NewFailure(FailureKind.Email), ExpectedKind.Customer, null);

		// UT-SV-SERVICEBASE-037
		[Fact]
		public Task ExecuteInTxAsync_CreationPhoneFailure_TranslatesException() =>
			AssertFailureAsync(true, FailurePhase.Creation, NewFailure(FailureKind.Phone), ExpectedKind.Customer, null);

		// UT-SV-SERVICEBASE-038
		[Fact]
		public Task ExecuteInTxAsync_CreationDbFailure_TranslatesException() =>
			AssertFailureAsync(true, FailurePhase.Creation, NewFailure(FailureKind.Db), ExpectedKind.Db, null);

		// UT-SV-SERVICEBASE-039
		[Fact]
		public Task ExecuteInTxAsync_CreationTimeoutFailure_TranslatesException() =>
			AssertFailureAsync(true, FailurePhase.Creation, NewFailure(FailureKind.Timeout), ExpectedKind.Timeout, null);

		// UT-SV-SERVICEBASE-040
		[Fact]
		public Task ExecuteInTxAsync_CreationOtherFailure_PropagatesOriginal() =>
			AssertFailureAsync(true, FailurePhase.Creation, NewFailure(FailureKind.Other), ExpectedKind.Other, null);

		// UT-SV-SERVICEBASE-041
		[Fact]
		public Task ExecuteInTxAsync_CreationCancellationFailure_PropagatesOriginal() =>
			AssertFailureAsync(true, FailurePhase.Creation, NewFailure(FailureKind.Cancellation), ExpectedKind.Cancellation, null);

		// UT-SV-SERVICEBASE-042
		[Fact]
		public Task ExecuteInTxAsync_DifferentCustomerTable_TranslatesToGenericDbException() =>
			AssertFailureAsync(true, FailurePhase.Action,
				NewPostgres(PostgresErrorCodes.UniqueViolation, "OtherTable", "uk_email"),
				ExpectedKind.Db, WriteName);

		// UT-SV-SERVICEBASE-043
		[Fact]
		public Task ExecuteInTxAsync_IncorrectCustomerTableCase_TranslatesToGenericDbException() =>
			AssertFailureAsync(true, FailurePhase.Action,
				NewPostgres(PostgresErrorCodes.UniqueViolation, "customers", "uk_email"),
				ExpectedKind.Db, WriteName);

		// UT-SV-SERVICEBASE-044
		[Fact]
		public Task ExecuteInTxAsync_UnknownCustomerConstraint_TranslatesToGenericDbException() =>
			AssertFailureAsync(true, FailurePhase.Action,
				NewPostgres(PostgresErrorCodes.UniqueViolation, "Customers", "uk_other"),
				ExpectedKind.Db, WriteName);

		// UT-SV-SERVICEBASE-045
		[Fact]
		public Task ExecuteInTxAsync_UnrelatedUniqueViolation_TranslatesToGenericDbException() =>
			AssertFailureAsync(true, FailurePhase.Action,
				NewPostgres(PostgresErrorCodes.UniqueViolation, "Accounts", "uk_account_other"),
				ExpectedKind.Db, WriteName);

		// UT-SV-SERVICEBASE-046
		[Fact]
		public Task ExecuteInTxAsync_CardConstraintWrongSqlState_TranslatesToGenericDbException() =>
			AssertFailureAsync(true, FailurePhase.Action,
				NewPostgres(PostgresErrorCodes.ForeignKeyViolation, "Cards", "uk_card_number"),
				ExpectedKind.Db, WriteName);

		// UT-SV-SERVICEBASE-047
		[Fact]
		public Task ExecuteInTxAsync_CustomerConstraintWrongSqlState_TranslatesToGenericDbException() =>
			AssertFailureAsync(true, FailurePhase.Action,
				NewPostgres(PostgresErrorCodes.ForeignKeyViolation, "Customers", "uk_phone"),
				ExpectedKind.Db, WriteName);

		// UT-SV-SERVICEBASE-048
		[Fact]
		public Task ExecuteInTxAsync_CommitDbFailure_RollsBackAndPreservesFailure() =>
			AssertFailureAsync(true, FailurePhase.Commit, NewFailure(FailureKind.Db), ExpectedKind.Db, WriteName);

		// UT-SV-SERVICEBASE-049
		[Fact]
		public Task ExecuteInTxAsync_CommitTimeoutFailure_RollsBackAndPreservesFailure() =>
			AssertFailureAsync(true, FailurePhase.Commit, NewFailure(FailureKind.Timeout), ExpectedKind.Timeout, WriteName);

		// UT-SV-SERVICEBASE-050
		[Fact]
		public Task ExecuteInTxAsync_CommitOtherFailure_RollsBackAndPreservesFailure() =>
			AssertFailureAsync(true, FailurePhase.Commit, NewFailure(FailureKind.Other), ExpectedKind.Other, WriteName);

		// UT-SV-SERVICEBASE-051
		[Fact]
		public Task ExecuteInTxAsync_CommitDeadlockFailure_RollsBackAndPreservesFailure() =>
			AssertFailureAsync(true, FailurePhase.Commit, NewFailure(FailureKind.Deadlock), ExpectedKind.Deadlock, WriteName);

		// UT-SV-SERVICEBASE-052
		[Fact]
		public Task ExecuteInTxAsync_CommitCardFailure_RollsBackAndPreservesFailure() =>
			AssertFailureAsync(true, FailurePhase.Commit, NewFailure(FailureKind.Card), ExpectedKind.Card, WriteName);

		// UT-SV-SERVICEBASE-053
		[Fact]
		public Task ExecuteInTxAsync_CommitEmailFailure_RollsBackAndPreservesFailure() =>
			AssertFailureAsync(true, FailurePhase.Commit, NewFailure(FailureKind.Email), ExpectedKind.Customer, WriteName);

		// UT-SV-SERVICEBASE-054
		[Fact]
		public Task ExecuteInTxAsync_DbActionRollbackFailure_PreservesPrimaryException() =>
			AssertRollbackFailureAsync(NewFailure(FailureKind.Db), ExpectedKind.Db, loggerFails: false);

		// UT-SV-SERVICEBASE-055
		[Fact]
		public Task ExecuteInTxAsync_DbActionRollbackAndLoggerFailure_PreservesPrimaryException() =>
			AssertRollbackFailureAsync(NewFailure(FailureKind.Db), ExpectedKind.Db, loggerFails: true);

		// UT-SV-SERVICEBASE-056
		[Fact]
		public Task ExecuteInTxAsync_OtherActionRollbackFailure_PreservesPrimaryException() =>
			AssertRollbackFailureAsync(NewFailure(FailureKind.Other), ExpectedKind.Other, loggerFails: false);

		// UT-SV-SERVICEBASE-057
		[Fact]
		public Task ExecuteInTxAsync_OtherActionRollbackAndLoggerFailure_PreservesPrimaryException() =>
			AssertRollbackFailureAsync(NewFailure(FailureKind.Other), ExpectedKind.Other, loggerFails: true);

		// UT-SV-SERVICEBASE-058
		[Fact]
		public Task ExecuteDbAsync_SuccessDisposeFailure_PreservesOutcome() =>
			AssertDisposeFailureAsync(false, null, ExpectedKind.Success, loggerFails: false);

		// UT-SV-SERVICEBASE-059
		[Fact]
		public Task ExecuteDbAsync_SuccessDisposeAndLoggerFailure_PreservesOutcome() =>
			AssertDisposeFailureAsync(false, null, ExpectedKind.Success, loggerFails: true);

		// UT-SV-SERVICEBASE-060
		[Fact]
		public Task ExecuteDbAsync_DbFailureDisposeFailure_PreservesOutcome() =>
			AssertDisposeFailureAsync(false, NewFailure(FailureKind.Db), ExpectedKind.Db, loggerFails: false);

		// UT-SV-SERVICEBASE-061
		[Fact]
		public Task ExecuteDbAsync_DbFailureDisposeAndLoggerFailure_PreservesOutcome() =>
			AssertDisposeFailureAsync(false, NewFailure(FailureKind.Db), ExpectedKind.Db, loggerFails: true);

		// UT-SV-SERVICEBASE-062
		[Fact]
		public Task ExecuteDbAsync_OtherFailureDisposeFailure_PreservesOutcome() =>
			AssertDisposeFailureAsync(false, NewFailure(FailureKind.Other), ExpectedKind.Other, loggerFails: false);

		// UT-SV-SERVICEBASE-063
		[Fact]
		public Task ExecuteInTxAsync_SuccessDisposeFailure_PreservesOutcome() =>
			AssertDisposeFailureAsync(true, null, ExpectedKind.Success, loggerFails: false);

		// UT-SV-SERVICEBASE-064
		[Fact]
		public Task ExecuteInTxAsync_SuccessDisposeAndLoggerFailure_PreservesOutcome() =>
			AssertDisposeFailureAsync(true, null, ExpectedKind.Success, loggerFails: true);

		// UT-SV-SERVICEBASE-065
		[Fact]
		public Task ExecuteInTxAsync_DbFailureDisposeFailure_PreservesOutcome() =>
			AssertDisposeFailureAsync(true, NewFailure(FailureKind.Db), ExpectedKind.Db, loggerFails: false);

		// UT-SV-SERVICEBASE-066
		[Fact]
		public Task ExecuteInTxAsync_DbFailureDisposeAndLoggerFailure_PreservesOutcome() =>
			AssertDisposeFailureAsync(true, NewFailure(FailureKind.Db), ExpectedKind.Db, loggerFails: true);

		// UT-SV-SERVICEBASE-067
		[Fact]
		public Task ExecuteInTxAsync_OtherFailureDisposeFailure_PreservesOutcome() =>
			AssertDisposeFailureAsync(true, NewFailure(FailureKind.Other), ExpectedKind.Other, loggerFails: false);

		// UT-SV-SERVICEBASE-068
		[Fact]
		public async Task ExecuteInTxAsync_RollbackDisposeAndLoggerFail_PreservesPrimaryException()
		{
			// Arrange
			var f = new Fixture();
			var original = NewFailure(FailureKind.Deadlock);
			var rollbackFailure = new InvalidOperationException("rollback failure");
			var disposeFailure = new InvalidOperationException("disposal failure");
			f.SetupCreate();
			f.SetupRollback(rollbackFailure);
			f.SetupDispose(disposeFailure);
			f.Logger.Failure = new InvalidOperationException("logging failure");

			// Act
			var actual = await Record.ExceptionAsync(() => f.Sut.Tx(f.Action(original), WriteName));

			// Assert
			AssertFailure(actual, original, ExpectedKind.Deadlock, WriteName);
			f.AssertCalls(CreateCall(true), ActionCall, RollbackCall, LogCall, DisposeCall, LogCall);
			f.AssertLogs(
				new ExpectedLog(rollbackFailure, WriteName, RollbackTemplate),
				new ExpectedLog(disposeFailure, WriteName, DisposeTemplate));
		}

		// -------------------- 共通検証処理 --------------------

		private static async Task AssertBaseCreationAsync(bool? parameter)
		{
			// Arrange
			var f = new Fixture();
			var transaction = parameter == true;
			f.SetupFactory();
			f.SetupOpen();
			f.SetupConnectionDispose();
			if (transaction)
			{
				f.SetupBegin();
				f.SetupTransactionDispose();
			}

			// Act
			var da = parameter.HasValue
				? await f.Sut.CreateBaseAsync(parameter.Value)
				: await f.Sut.CreateBaseAsync();

			try
			{
				// Assert：後片付け前に生成状態と呼出し順序を確認する。
				Assert.IsType<global::ServerProject.Common.DataAccess>(da);
				Assert.Same(f.Connection.Object, da.DbConnection);
				Assert.Equal(transaction, da.UseTransaction);
				if (transaction)
				{
					Assert.Same(f.Transaction.Object, da.DbTransaction);
					f.AssertCalls(FactoryCall, OpenCall, BeginCall);
				}
				else
				{
					Assert.Null(da.DbTransaction);
					f.AssertCalls(FactoryCall, OpenCall);
				}
				f.AssertLogs();
			}
			finally
			{
				da.Dispose();
			}

			// Act と明示的な後片付けを区別する。
			if (transaction)
				f.AssertCalls(FactoryCall, OpenCall, BeginCall, TransactionDisposeCall, ConnectionDisposeCall);
			else
				f.AssertCalls(FactoryCall, OpenCall, ConnectionDisposeCall);
			f.AssertLogs();
		}

		private static async Task AssertAwaitsActionAsync(bool transaction)
		{
			// Arrange：時間待ちではなく完了通知で Action の実行を制御する。
			var f = new Fixture();
			f.SetupCreate();
			f.SetupDispose();
			if (transaction)
				f.SetupCommit();

			var started = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
			var gate = new TaskCompletionSource<Result>(TaskCreationOptions.RunContinuationsAsynchronously);
			var action = f.Action(gate: gate.Task, started: () => started.TrySetResult(true));

			// Act
			var running = transaction ? f.Sut.Tx(action) : f.Sut.Db(action);
			try
			{
				await started.Task.WaitAsync(WaitLimit);
				Assert.False(running.IsCompleted);
				Assert.Equal(new[] { CreateCall(transaction), ActionCall }, f.Calls.ToArray());
			}
			finally
			{
				gate.TrySetResult(f.Result);
			}

			var actual = await running.WaitAsync(WaitLimit);

			// Assert
			Assert.Same(f.Result, actual);
			f.AssertCalls(transaction
				? new[] { CreateCall(true), ActionCall, CommitCall, DisposeCall }
				: new[] { CreateCall(false), ActionCall, DisposeCall });
			f.AssertLogs();
		}

		private static async Task AssertFailureAsync(
			bool transaction, FailurePhase phase, Exception failure, ExpectedKind expected, string? operation)
		{
			// Arrange
			var f = new Fixture();
			f.SetupCreate(phase == FailurePhase.Creation ? failure : null);

			if (phase != FailurePhase.Creation)
			{
				f.SetupDispose();
				if (transaction)
					f.SetupRollback();

				if (phase == FailurePhase.Commit)
					f.SetupCommit(failure);
			}

			var action = f.Action(phase == FailurePhase.Action ? failure : null);

			// Act
			var task = Run(f.Sut, transaction, action, operation);
			var actual = await Record.ExceptionAsync(() => task);

			// Assert
			AssertFailure(actual, failure, expected, operation ?? DefaultName(transaction));
			if (expected == ExpectedKind.Cancellation)
				Assert.True(task.IsCanceled);

			if (phase == FailurePhase.Creation)
				f.AssertCalls(CreateCall(transaction));
			else if (phase == FailurePhase.Commit)
				f.AssertCalls(CreateCall(true), ActionCall, CommitCall, RollbackCall, DisposeCall);
			else if (transaction)
				f.AssertCalls(CreateCall(true), ActionCall, RollbackCall, DisposeCall);
			else
				f.AssertCalls(CreateCall(false), ActionCall, DisposeCall);

			f.AssertLogs();
		}

		private static async Task AssertVoidAsync(bool transaction, Exception? failure, string? operation)
		{
			// Arrange
			var f = new Fixture();
			f.SetupCreate();
			f.SetupDispose();
			if (transaction)
			{
				if (failure is null)
					f.SetupCommit();
				else
					f.SetupRollback();
			}

			var action = f.VoidAction(failure);

			// Act：非ジェネリックのオーバーロードを明示的に呼ぶ。
			var task = transaction
				? (operation is null ? f.Sut.TxVoid(action) : f.Sut.TxVoid(action, operation))
				: (operation is null ? f.Sut.DbVoid(action) : f.Sut.DbVoid(action, operation));
			var actual = await Record.ExceptionAsync(() => task);

			// Assert
			if (failure is null)
				Assert.Null(actual);
			else
				AssertFailure(actual, failure, transaction ? ExpectedKind.Timeout : ExpectedKind.Db,
					operation ?? DefaultName(transaction));

			f.AssertCalls(transaction
				? new[] { CreateCall(true), ActionCall, failure is null ? CommitCall : RollbackCall, DisposeCall }
				: new[] { CreateCall(false), ActionCall, DisposeCall });
			f.AssertLogs();
		}

		private static async Task AssertRollbackFailureAsync(
			Exception original, ExpectedKind expected, bool loggerFails)
		{
			// Arrange
			var f = new Fixture();
			var rollbackFailure = new InvalidOperationException("rollback failure");
			f.SetupCreate();
			f.SetupRollback(rollbackFailure);
			f.SetupDispose();
			if (loggerFails)
				f.Logger.Failure = new InvalidOperationException("logging failure");

			// Act
			var actual = await Record.ExceptionAsync(() => f.Sut.Tx(f.Action(original), WriteName));

			// Assert
			AssertFailure(actual, original, expected, WriteName);
			f.AssertCalls(CreateCall(true), ActionCall, RollbackCall, LogCall, DisposeCall);
			f.AssertLogs(new ExpectedLog(rollbackFailure, WriteName, RollbackTemplate));
		}

		private static async Task AssertDisposeFailureAsync(
			bool transaction, Exception? original, ExpectedKind expected, bool loggerFails)
		{
			// Arrange
			var f = new Fixture();
			var disposeFailure = new InvalidOperationException("disposal failure");
			var operation = transaction ? WriteName : QueryName;
			f.SetupCreate();
			f.SetupDispose(disposeFailure);
			if (transaction)
			{
				if (original is null)
					f.SetupCommit();
				else
					f.SetupRollback();
			}
			if (loggerFails)
				f.Logger.Failure = new InvalidOperationException("logging failure");

			// Act / Assert
			var task = Run(f.Sut, transaction, f.Action(original), operation);
			if (original is null)
			{
				var actual = await task;
				Assert.Same(f.Result, actual);
			}
			else
			{
				var actual = await Record.ExceptionAsync(() => task);
				AssertFailure(actual, original, expected, operation);
			}

			f.AssertCalls(transaction
				? new[] { CreateCall(true), ActionCall, original is null ? CommitCall : RollbackCall, DisposeCall, LogCall }
				: new[] { CreateCall(false), ActionCall, DisposeCall, LogCall });
			f.AssertLogs(new ExpectedLog(disposeFailure, operation, DisposeTemplate));
		}

		private static Task<Result> Run(
			ExposedServiceBase sut, bool transaction, Func<IDataAccess, Task<Result>> action, string? operation)
		{
			return transaction
				? (operation is null ? sut.Tx(action) : sut.Tx(action, operation))
				: (operation is null ? sut.Db(action) : sut.Db(action, operation));
		}

		private static string DefaultName(bool transaction) => transaction ? DefaultWriteName : DefaultQueryName;

		private static string CreateCall(bool transaction) => transaction ? "Create(true)" : "Create(false)";

		private enum FailurePhase { Action, Creation, Commit }

		private enum FailureKind { Db, Timeout, Other, Cancellation, Deadlock, Card, Email, Phone }

		private enum ExpectedKind { Success, Db, Timeout, Other, Cancellation, Deadlock, Card, Customer }

		private static Exception NewFailure(FailureKind kind) => kind switch
		{
			FailureKind.Db => new TestDbException("database failure"),
			FailureKind.Timeout => new TimeoutException("timeout failure"),
			FailureKind.Other => new InvalidOperationException("primary failure"),
			FailureKind.Cancellation => new OperationCanceledException(new CancellationToken(canceled: true)),
			FailureKind.Deadlock => NewPostgres(PostgresErrorCodes.DeadlockDetected),
			FailureKind.Card => NewPostgres(PostgresErrorCodes.UniqueViolation, "Cards", "uk_card_number"),
			FailureKind.Email => NewPostgres(PostgresErrorCodes.UniqueViolation, "Customers", "uk_email"),
			FailureKind.Phone => NewPostgres(PostgresErrorCodes.UniqueViolation, "Customers", "uk_phone"),
			_ => throw new ArgumentOutOfRangeException(nameof(kind))
		};

		private static PostgresException NewPostgres(string sqlState, string? table = null, string? constraint = null) =>
			new("UT database failure", "ERROR", "ERROR", sqlState, tableName: table, constraintName: constraint);

		private static void AssertFailure(Exception? actual, Exception original, ExpectedKind expected, string operation)
		{
			// 例外分類はテストケース側の指定による。製品のフィルター条件を再実装しない。
			switch (expected)
			{
				case ExpectedKind.Db:
					{
						var ex = Assert.IsType<UnableToOperateDBException>(actual);
						Assert.Equal($"{operation} failed.", ex.Message);
						Assert.Same(original, ex.InnerException);
						break;
					}
				case ExpectedKind.Timeout:
					{
						var ex = Assert.IsType<UnableToOperateDBException>(actual);
						Assert.Equal($"{operation} timed out.", ex.Message);
						Assert.Same(original, ex.InnerException);
						break;
					}
				case ExpectedKind.Deadlock:
					{
						var ex = Assert.IsType<DbDeadlockException>(actual);
						Assert.Equal($"{operation} failed due to a database deadlock.", ex.Message);
						Assert.Same(original, ex.InnerException);
						break;
					}
				case ExpectedKind.Card:
					{
						var ex = Assert.IsType<CardNumberConflictException>(actual);
						Assert.Equal("The generated card number already exists.", ex.Message);
						Assert.Same(original, ex.InnerException);
						break;
					}
				case ExpectedKind.Customer:
					{
						var ex = Assert.IsType<CustomerOperationException>(actual);
						Assert.Equal(CustomerErrorCode.DuplicateCustomer, ex.ErrorCode);
						Assert.Equal("The phone number or email address is already registered.", ex.Message);
						Assert.Same(original, ex.InnerException);
						break;
					}
				case ExpectedKind.Other:
					Assert.Same(original, actual);
					Assert.Contains(nameof(Raise), original.StackTrace ?? string.Empty);
					break;
				case ExpectedKind.Cancellation:
					{
						var ex = Assert.IsAssignableFrom<OperationCanceledException>(actual);
						var canceled = Assert.IsAssignableFrom<OperationCanceledException>(original);
						Assert.Equal(canceled.CancellationToken, ex.CancellationToken);
						Assert.True(ex.CancellationToken.IsCancellationRequested);
						break;
					}
				default:
					throw new ArgumentOutOfRangeException(nameof(expected));
			}
		}

		// Task.FromException のみでは元の送出箇所がないため、意図的な送出元を保持する。
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static void Raise(Exception exception) => throw exception;

		private static Task<T> Faulted<T>(Exception failure)
		{
			try
			{
				Raise(failure);
				throw new InvalidOperationException("Test helper did not throw.");
			}
			catch (Exception caught)
			{
				return Task.FromException<T>(caught);
			}
		}

		private sealed class TestDbException : DbException
		{
			public TestDbException(string message) : base(message) { }
		}

		private sealed class Result { }

		// protected API を反射なしで公開し、CreateConnectionAsync の基底実装と置換経路を分離。
		private sealed class ExposedServiceBase : ServiceBase
		{
			public ExposedServiceBase(IConnectionFactory factory, ILogger logger) : base(factory, logger) { }

			public IConnectionFactory ConnectionFactory => _connectionFactory;

			public Func<bool, Task<IDataAccess>>? CreateOverride { get; set; }

			protected override Task<IDataAccess> CreateConnectionAsync(bool transaction = false) =>
				CreateOverride is null
					? base.CreateConnectionAsync(transaction)
					: CreateOverride(transaction);

			public Task<IDataAccess> CreateBaseAsync() => base.CreateConnectionAsync();

			public Task<IDataAccess> CreateBaseAsync(bool transaction) => base.CreateConnectionAsync(transaction);

			public Task<Result> Db(Func<IDataAccess, Task<Result>> action) => ExecuteDbAsync<Result>(action);

			public Task<Result> Db(Func<IDataAccess, Task<Result>> action, string operation) =>
				ExecuteDbAsync<Result>(action, operation);

			public Task<Result> Tx(Func<IDataAccess, Task<Result>> action) => ExecuteInTxAsync<Result>(action);

			public Task<Result> Tx(Func<IDataAccess, Task<Result>> action, string operation) =>
				ExecuteInTxAsync<Result>(action, operation);

			public Task DbVoid(Func<IDataAccess, Task> action) => ExecuteDbAsync(action);

			public Task DbVoid(Func<IDataAccess, Task> action, string operation) => ExecuteDbAsync(action, operation);

			public Task TxVoid(Func<IDataAccess, Task> action) => ExecuteInTxAsync(action);

			public Task TxVoid(Func<IDataAccess, Task> action, string operation) => ExecuteInTxAsync(action, operation);
		}

		private sealed class Fixture
		{
			public Mock<IConnectionFactory> Factory { get; } = new(MockBehavior.Strict);
			public Mock<IDbConnection> Connection { get; } = new(MockBehavior.Strict);
			public Mock<IDbTransaction> Transaction { get; } = new(MockBehavior.Strict);
			public Mock<IDataAccess> Access { get; } = new(MockBehavior.Strict);
			public ConcurrentQueue<string> Calls { get; } = new();
			public ConcurrentQueue<IDataAccess> ActionArguments { get; } = new();
			public RecordingLogger Logger { get; }
			public ExposedServiceBase Sut { get; }
			public Result Result { get; } = new();

			public Fixture()
			{
				Logger = new RecordingLogger(Calls);
				Sut = new ExposedServiceBase(Factory.Object, Logger);
			}

			private void Record(string call, Exception? failure = null)
			{
				Calls.Enqueue(call);
				if (failure is not null)
					Raise(failure);
			}

			public void SetupFactory(Exception? failure = null) =>
				Factory.Setup(x => x.GetConnection()).Returns(() =>
				{
					Record(FactoryCall, failure);
					return Connection.Object;
				});

			public void SetupOpen(Exception? failure = null) =>
				Connection.Setup(x => x.Open()).Callback(() => Record(OpenCall, failure));

			public void SetupBegin(Exception? failure = null) =>
				Connection.Setup(x => x.BeginTransaction(IsolationLevel.ReadCommitted)).Returns(() =>
				{
					Record(BeginCall, failure);
					return Transaction.Object;
				});

			public void SetupConnectionDispose(Exception? failure = null) =>
				Connection.Setup(x => x.Dispose()).Callback(() => Record(ConnectionDisposeCall, failure));

			public void SetupTransactionDispose() =>
				Transaction.Setup(x => x.Dispose()).Callback(() => Record(TransactionDisposeCall));

			public void SetupCreate(Exception? failure = null)
			{
				Sut.CreateOverride = transaction =>
				{
					Calls.Enqueue(CreateCall(transaction));
					return failure is null ? Task.FromResult(Access.Object) : Faulted<IDataAccess>(failure);
				};
			}

			public void SetupCommit(Exception? failure = null) =>
				Access.Setup(x => x.Commit()).Callback(() => Record(CommitCall, failure));

			public void SetupRollback(Exception? failure = null) =>
				Access.Setup(x => x.Rollback()).Callback(() => Record(RollbackCall, failure));

			public void SetupDispose(Exception? failure = null) =>
				Access.Setup(x => x.Dispose()).Callback(() => Record(DisposeCall, failure));

			public Func<IDataAccess, Task<Result>> Action(
				Exception? failure = null, Task<Result>? gate = null, System.Action? started = null)
			{
				return da =>
				{
					Calls.Enqueue(ActionCall);
					ActionArguments.Enqueue(da);
					started?.Invoke();
					return failure is not null ? Faulted<Result>(failure) : gate ?? Task.FromResult(Result);
				};
			}

			public Func<IDataAccess, Task> VoidAction(Exception? failure)
			{
				return da =>
				{
					Calls.Enqueue(ActionCall);
					ActionArguments.Enqueue(da);
					return failure is null ? Task.CompletedTask : Faulted<Result>(failure);
				};
			}

			public void AssertCalls(params string[] expected)
			{
				Assert.Equal(expected, Calls.ToArray());
				var arguments = ActionArguments.ToArray();
				Assert.Equal(expected.Count(x => x == ActionCall), arguments.Length);
				Assert.All(arguments, da => Assert.Same(Access.Object, da));

				Times Count(string name) => Times.Exactly(expected.Count(x => x == name));

				Factory.Verify(x => x.GetConnection(), Count(FactoryCall));
				Connection.Verify(x => x.Open(), Count(OpenCall));
				Connection.Verify(x => x.BeginTransaction(IsolationLevel.ReadCommitted), Count(BeginCall));
				Connection.Verify(x => x.Dispose(), Count(ConnectionDisposeCall));
				Transaction.Verify(x => x.Dispose(), Count(TransactionDisposeCall));
				Access.Verify(x => x.Commit(), Count(CommitCall));
				Access.Verify(x => x.Rollback(), Count(RollbackCall));
				Access.Verify(x => x.Dispose(), Count(DisposeCall));

				Factory.VerifyNoOtherCalls();
				Connection.VerifyNoOtherCalls();
				Transaction.VerifyNoOtherCalls();
				Access.VerifyNoOtherCalls();
			}

			public void AssertLogs(params ExpectedLog[] expected)
			{
				var entries = Logger.Entries.ToArray();
				Assert.Equal(expected.Length, entries.Length);
				for (var i = 0; i < expected.Length; i++)
				{
					var actual = entries[i];
					var item = expected[i];
					Assert.Equal(LogLevel.Error, actual.Level);
					Assert.Same(item.Exception, actual.Exception);
					Assert.Equal(item.Operation, ReadString(actual, "Operation"));
					Assert.Equal(item.Template, ReadString(actual, "{OriginalFormat}"));
					if (item.Resource is not null)
					{
						Assert.Equal(4, actual.State.Length);
						Assert.Equal("DataAccess", ReadString(actual, "Component"));
						Assert.Equal(item.Resource, ReadString(actual, "Resource"));
					}
					else
					{
						Assert.Equal(2, actual.State.Length);
					}
				}
			}

			private static string ReadString(LogEntry entry, string key)
			{
				var field = Assert.Single(entry.State, pair => pair.Key == key);
				return Assert.IsType<string>(field.Value);
			}
		}

		private sealed record ExpectedLog(
			Exception Exception, string Operation, string Template, string? Resource = null);

		private sealed record LogEntry(
			LogLevel Level, Exception? Exception, KeyValuePair<string, object?>[] State);

		private sealed class RecordingLogger : ILogger
		{
			private readonly ConcurrentQueue<string> _calls;
			public ConcurrentQueue<LogEntry> Entries { get; } = new();
			public Exception? Failure { get; set; }

			public RecordingLogger(ConcurrentQueue<string> calls) => _calls = calls;

			public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

			public bool IsEnabled(LogLevel logLevel) => true;

			public void Log<TState>(
				LogLevel logLevel, EventId eventId, TState state, Exception? exception,
				Func<TState, Exception?, string> formatter)
			{
				var fields = state is IEnumerable<KeyValuePair<string, object?>> structured
					? structured.ToArray()
					: Array.Empty<KeyValuePair<string, object?>>();
				Entries.Enqueue(new LogEntry(logLevel, exception, fields));
				_calls.Enqueue(LogCall);
				if (Failure is not null)
					Raise(Failure);
			}
		}
	}
}