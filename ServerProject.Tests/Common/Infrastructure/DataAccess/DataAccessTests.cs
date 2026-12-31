using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using SutDataAccess = ServerProject.Common.DataAccess;

namespace ServerProject.Tests.Common.Infrastructure.DataAccess
{
	public class DataAccessTests
	{
		private const string NoActiveTransaction = "No active transaction to commit.";
		private const string CleanupLogTemplate =
			"Database resource cleanup failed. Component={Component} Operation={Operation} Resource={Resource}";

		private const string OpenCall = "C.Open";
		private const string BeginReadCommitted = "C.BeginTransaction(ReadCommitted)";
		private const string BeginSerializable = "C.BeginTransaction(Serializable)";
		private const string CommitCall = "T.Commit";
		private const string RollbackCall = "T.Rollback";
		private const string DisposeTransactionCall = "T.Dispose";
		private const string DisposeConnectionCall = "C.Dispose";

		// UT-SV-DATAACCESS-001
		[Fact]
		public void Constructor_NullConnection_ThrowsArgumentNullException()
		{
			// Arrange
			var f = new TestFixture();

			// Act
			var exception = Assert.Throws<ArgumentNullException>(() =>
			{
				_ = new SutDataAccess(null!, f.Logger);
			});

			// Assert
			Assert.Equal("connection", exception.ParamName);
			f.VerifyCalls();
			f.AssertLogs();
		}

		// UT-SV-DATAACCESS-002
		[Fact]
		public void Constructor_NullLogger_ThrowsArgumentNullException()
		{
			// Arrange
			var f = new TestFixture();

			// Act
			var exception = Assert.Throws<ArgumentNullException>(() =>
			{
				_ = new SutDataAccess(f.Connection.Object, null!);
			});

			// Assert
			Assert.Equal("logger", exception.ParamName);
			f.VerifyCalls();
			f.AssertLogs();
		}

		// UT-SV-DATAACCESS-003
		[Fact]
		public void Constructor_DefaultArguments_OpensConnectionWithoutTransaction()
		{
			// Arrange
			var f = new TestFixture();
			f.SetupOpen();

			// Act
			var sut = new SutDataAccess(f.Connection.Object, f.Logger);

			// Assert
			f.AssertState(sut, useTransaction: false, activeTransaction: false);
			f.VerifyCalls(OpenCall);
			f.AssertLogs();
		}

		// UT-SV-DATAACCESS-004
		[Fact]
		public void Constructor_TransactionRequested_BeginsReadCommittedTransaction()
		{
			// Arrange
			var f = new TestFixture();
			f.SetupOpen();
			f.SetupBegin(IsolationLevel.ReadCommitted);

			// Act
			var sut = new SutDataAccess(f.Connection.Object, f.Logger, useTransaction: true);

			// Assert
			f.AssertState(sut, useTransaction: true, activeTransaction: true);
			f.VerifyCalls(OpenCall, BeginReadCommitted);
			f.AssertLogs();
		}

		// UT-SV-DATAACCESS-005
		[Fact]
		public void Constructor_CustomIsolationLevel_PassesSpecifiedLevel()
		{
			// Arrange
			var f = new TestFixture();
			f.SetupOpen();
			f.SetupBegin(IsolationLevel.Serializable);

			// Act
			var sut = new SutDataAccess(f.Connection.Object, f.Logger, true, IsolationLevel.Serializable);

			// Assert
			f.AssertState(sut, useTransaction: true, activeTransaction: true);
			f.VerifyCalls(OpenCall, BeginSerializable);
			f.AssertLogs();
		}

		// UT-SV-DATAACCESS-006
		[Fact]
		public void Constructor_OpenFails_DisposesConnectionAndRethrowsOriginal()
		{
			VerifyConstructorFailure(beginFails: false, cleanupFails: false, loggerFails: false);
		}

		// UT-SV-DATAACCESS-007
		[Fact]
		public void Constructor_OpenAndDisposeFail_LogsCleanupAndRethrowsOriginal()
		{
			VerifyConstructorFailure(beginFails: false, cleanupFails: true, loggerFails: false);
		}

		// UT-SV-DATAACCESS-008
		[Fact]
		public void Constructor_OpenDisposeAndLoggerFail_RethrowsOriginal()
		{
			VerifyConstructorFailure(beginFails: false, cleanupFails: true, loggerFails: true);
		}

		// UT-SV-DATAACCESS-009
		[Fact]
		public void Constructor_BeginTransactionFails_DisposesConnectionAndRethrowsOriginal()
		{
			VerifyConstructorFailure(beginFails: true, cleanupFails: false, loggerFails: false);
		}

		// UT-SV-DATAACCESS-010
		[Fact]
		public void Constructor_BeginTransactionAndDisposeFail_LogsCleanupAndRethrowsOriginal()
		{
			VerifyConstructorFailure(beginFails: true, cleanupFails: true, loggerFails: false);
		}

		// UT-SV-DATAACCESS-011
		[Fact]
		public void Constructor_BeginTransactionDisposeAndLoggerFail_RethrowsOriginal()
		{
			VerifyConstructorFailure(beginFails: true, cleanupFails: true, loggerFails: true);
		}

		// UT-SV-DATAACCESS-012
		[Fact]
		public void Commit_WithoutTransaction_ThrowsInvalidOperationException()
		{
			VerifyWithoutTransaction(commit: true);
		}

		// UT-SV-DATAACCESS-013
		[Fact]
		public void Commit_CommitSucceeds_ClearsTransaction()
		{
			VerifyTransactionCompletion(commit: true, operationFails: false, cleanupFails: false, loggerFails: false);
		}

		// UT-SV-DATAACCESS-014
		[Fact]
		public void Commit_CommitSucceedsAndDisposeFails_PreservesSuccess()
		{
			VerifyTransactionCompletion(commit: true, operationFails: false, cleanupFails: true, loggerFails: false);
		}

		// UT-SV-DATAACCESS-015
		[Fact]
		public void Commit_CommitFails_RethrowsOriginal()
		{
			VerifyTransactionCompletion(commit: true, operationFails: true, cleanupFails: false, loggerFails: false);
		}

		// UT-SV-DATAACCESS-016
		[Fact]
		public void Commit_CommitFailsAndDisposeFails_RethrowsOriginal()
		{
			VerifyTransactionCompletion(commit: true, operationFails: true, cleanupFails: true, loggerFails: false);
		}

		// UT-SV-DATAACCESS-017
		[Fact]
		public void Commit_CommitSucceedsAndDisposeFailsAndLoggerFails_PreservesSuccess()
		{
			VerifyTransactionCompletion(commit: true, operationFails: false, cleanupFails: true, loggerFails: true);
		}

		// UT-SV-DATAACCESS-018
		[Fact]
		public void Commit_CommitFailsAndDisposeFailsAndLoggerFails_RethrowsOriginal()
		{
			VerifyTransactionCompletion(commit: true, operationFails: true, cleanupFails: true, loggerFails: true);
		}

		// UT-SV-DATAACCESS-019
		[Fact]
		public void Commit_AfterTransactionCompleted_DoesNotOperateTransactionAgain()
		{
			VerifyCompletedTransactionCannotBeOperatedAgain(commit: true);
		}

		// UT-SV-DATAACCESS-020
		[Fact]
		public void Rollback_WithoutTransaction_DoesNothing()
		{
			VerifyWithoutTransaction(commit: false);
		}

		// UT-SV-DATAACCESS-021
		[Fact]
		public void Rollback_RollbackSucceeds_ClearsTransaction()
		{
			VerifyTransactionCompletion(commit: false, operationFails: false, cleanupFails: false, loggerFails: false);
		}

		// UT-SV-DATAACCESS-022
		[Fact]
		public void Rollback_RollbackSucceedsAndDisposeFails_PreservesSuccess()
		{
			VerifyTransactionCompletion(commit: false, operationFails: false, cleanupFails: true, loggerFails: false);
		}

		// UT-SV-DATAACCESS-023
		[Fact]
		public void Rollback_RollbackFails_RethrowsOriginal()
		{
			VerifyTransactionCompletion(commit: false, operationFails: true, cleanupFails: false, loggerFails: false);
		}

		// UT-SV-DATAACCESS-024
		[Fact]
		public void Rollback_RollbackFailsAndDisposeFails_RethrowsOriginal()
		{
			VerifyTransactionCompletion(commit: false, operationFails: true, cleanupFails: true, loggerFails: false);
		}

		// UT-SV-DATAACCESS-025
		[Fact]
		public void Rollback_RollbackSucceedsAndDisposeFailsAndLoggerFails_PreservesSuccess()
		{
			VerifyTransactionCompletion(commit: false, operationFails: false, cleanupFails: true, loggerFails: true);
		}

		// UT-SV-DATAACCESS-026
		[Fact]
		public void Rollback_RollbackFailsAndDisposeFailsAndLoggerFails_RethrowsOriginal()
		{
			VerifyTransactionCompletion(commit: false, operationFails: true, cleanupFails: true, loggerFails: true);
		}

		// UT-SV-DATAACCESS-027
		[Fact]
		public void Rollback_AfterTransactionCompleted_DoesNotOperateTransactionAgain()
		{
			VerifyCompletedTransactionCannotBeOperatedAgain(commit: false);
		}

		// UT-SV-DATAACCESS-028
		[Fact]
		public void Dispose_WithoutTransaction_ReleasesResourcesAndBecomesDisposed()
		{
			VerifyDisposal(useTransaction: false, transactionDisposeFails: false, connectionDisposeFails: false, loggerFails: false);
		}

		// UT-SV-DATAACCESS-029
		[Fact]
		public void Dispose_WithActiveTransaction_ReleasesResourcesAndBecomesDisposed()
		{
			VerifyDisposal(useTransaction: true, transactionDisposeFails: false, connectionDisposeFails: false, loggerFails: false);
		}

		// UT-SV-DATAACCESS-030
		[Fact]
		public void Dispose_TransactionDisposeFails_AttemptsCleanupAndBecomesDisposed()
		{
			VerifyDisposal(useTransaction: true, transactionDisposeFails: true, connectionDisposeFails: false, loggerFails: false);
		}

		// UT-SV-DATAACCESS-031
		[Fact]
		public void Dispose_ConnectionDisposeFails_AttemptsCleanupAndBecomesDisposed()
		{
			VerifyDisposal(useTransaction: true, transactionDisposeFails: false, connectionDisposeFails: true, loggerFails: false);
		}

		// UT-SV-DATAACCESS-032
		[Fact]
		public void Dispose_BothDisposalsFail_AttemptsCleanupAndBecomesDisposed()
		{
			VerifyDisposal(useTransaction: true, transactionDisposeFails: true, connectionDisposeFails: true, loggerFails: false);
		}

		// UT-SV-DATAACCESS-033
		[Fact]
		public void Dispose_WithoutTransactionConnectionDisposeFails_AttemptsCleanupAndBecomesDisposed()
		{
			VerifyDisposal(useTransaction: false, transactionDisposeFails: false, connectionDisposeFails: true, loggerFails: false);
		}

		// UT-SV-DATAACCESS-034
		[Fact]
		public void Dispose_BothDisposalsAndLoggerFail_AttemptsCleanupAndBecomesDisposed()
		{
			VerifyDisposal(useTransaction: true, transactionDisposeFails: true, connectionDisposeFails: true, loggerFails: true);
		}

		// UT-SV-DATAACCESS-035
		[Fact]
		public void Commit_AfterDispose_ThrowsObjectDisposedException()
		{
			VerifyOperationAfterDispose(commit: true);
		}

		// UT-SV-DATAACCESS-036
		[Fact]
		public void Rollback_AfterDispose_ThrowsObjectDisposedException()
		{
			VerifyOperationAfterDispose(commit: false);
		}

		// 006～011：コンストラクタの元例外・接続解放・ログ失敗の組合せ。
		private static void VerifyConstructorFailure(bool beginFails, bool cleanupFails, bool loggerFails)
		{
			// Arrange
			var f = new TestFixture();
			var primary = new InvalidOperationException("primary failure");
			var cleanup = cleanupFails ? new InvalidOperationException("cleanup failure") : null;
			f.Logger.Failure = loggerFails ? new InvalidOperationException("logging failure") : null;

			f.SetupOpen(beginFails ? null : primary);
			if (beginFails)
				f.SetupBegin(IsolationLevel.ReadCommitted, primary);

			f.SetupConnectionDispose(cleanup);

			var expectedCalls = new List<string> { OpenCall };
			if (beginFails)
				expectedCalls.Add(BeginReadCommitted);
			expectedCalls.Add(DisposeConnectionCall);

			// Act
			var actual = Assert.Throws<InvalidOperationException>(() =>
			{
				_ = new SutDataAccess(f.Connection.Object, f.Logger, useTransaction: true);
			});

			// Assert
			AssertOriginalException(primary, actual);
			if (cleanup is not null)
			{
				expectedCalls.Add(LogCall("Constructor", "Connection"));
				f.AssertLogs(new ExpectedLog("Constructor", "Connection", cleanup));
			}
			else
			{
				f.AssertLogs();
			}

			f.VerifyCalls(expectedCalls.ToArray());
		}

		// 012、020：非トランザクションモードの Commit / Rollback。
		private static void VerifyWithoutTransaction(bool commit)
		{
			// Arrange
			var f = new TestFixture();
			var sut = f.CreateSut(useTransaction: false);

			// Act / Assert
			if (commit)
			{
				var actual = Assert.Throws<InvalidOperationException>(sut.Commit);
				Assert.Equal(NoActiveTransaction, actual.Message);
			}
			else
			{
				Assert.Null(Record.Exception(sut.Rollback));
			}

			f.AssertState(sut, useTransaction: false, activeTransaction: false);
			f.VerifyCalls(OpenCall);
			f.AssertLogs();
		}

		// 013～018、021～026：処理成否・トランザクション解放・ログ失敗の組合せ。
		private static void VerifyTransactionCompletion(
			bool commit, bool operationFails, bool cleanupFails, bool loggerFails)
		{
			// Arrange
			var f = new TestFixture();
			var sut = f.CreateSut(useTransaction: true);
			var primary = operationFails ? new InvalidOperationException("primary failure") : null;
			var cleanup = cleanupFails ? new InvalidOperationException("cleanup failure") : null;
			f.Logger.Failure = loggerFails ? new InvalidOperationException("logging failure") : null;
			f.SetupOperation(commit, primary);
			f.SetupTransactionDispose(sut, cleanup);

			Action operation = commit ? sut.Commit : sut.Rollback;
			var operationName = commit ? "Commit" : "Rollback";
			var expectedCalls = new List<string>
			{
				OpenCall, BeginReadCommitted, commit ? CommitCall : RollbackCall, DisposeTransactionCall
			};

			// Act / Assert：処理が発生させた例外と後続の解放例外を区別する。
			if (primary is not null)
			{
				var actual = Assert.Throws<InvalidOperationException>(operation);
				AssertOriginalException(primary, actual);
			}
			else
			{
				Assert.Null(Record.Exception(operation));
			}

			f.AssertState(sut, useTransaction: true, activeTransaction: false);
			f.AssertReleaseSnapshots(1);

			if (cleanup is not null)
			{
				expectedCalls.Add(LogCall(operationName, "Transaction"));
				f.AssertLogs(new ExpectedLog(operationName, "Transaction", cleanup));
			}
			else
			{
				f.AssertLogs();
			}

			f.VerifyCalls(expectedCalls.ToArray());
		}

		// 019、027：完了したトランザクションの再操作と最後の接続解放。
		private static void VerifyCompletedTransactionCannotBeOperatedAgain(bool commit)
		{
			// Arrange
			var f = new TestFixture();
			var sut = f.CreateSut(useTransaction: true);
			f.SetupOperation(commit);
			f.SetupTransactionDispose(sut);
			f.SetupConnectionDispose(sut: sut);

			Action operation = commit ? sut.Commit : sut.Rollback;

			// Act / Assert：初回完了。
			Assert.Null(Record.Exception(operation));
			f.AssertState(sut, useTransaction: true, activeTransaction: false);
			f.AssertReleaseSnapshots(1);

			// 完了後の Commit / Rollback はトランザクションに触れない。
			var actual = Assert.Throws<InvalidOperationException>(sut.Commit);
			Assert.Equal(NoActiveTransaction, actual.Message);
			Assert.Null(Record.Exception(sut.Rollback));
			f.AssertState(sut, useTransaction: true, activeTransaction: false);
			f.AssertReleaseSnapshots(1);
			f.VerifyCalls(OpenCall, BeginReadCommitted, commit ? CommitCall : RollbackCall, DisposeTransactionCall);
			f.AssertLogs();

			// 最後の Dispose は接続のみ解放し、トランザクションを再解放しない。
			Assert.Null(Record.Exception(sut.Dispose));
			f.AssertState(sut, useTransaction: true, activeTransaction: false);
			f.AssertReleaseSnapshots(2);
			f.VerifyCalls(OpenCall, BeginReadCommitted, commit ? CommitCall : RollbackCall,
				DisposeTransactionCall, DisposeConnectionCall);
			f.AssertLogs();
		}

		// 028～034：Dispose のリソース解放順序・冪等性・障害後の状態。
		private static void VerifyDisposal(
			bool useTransaction, bool transactionDisposeFails, bool connectionDisposeFails, bool loggerFails)
		{
			// Arrange
			var f = new TestFixture();
			var sut = f.CreateSut(useTransaction);
			var transactionFailure = transactionDisposeFails
				? new InvalidOperationException("transaction cleanup failure") : null;
			var connectionFailure = connectionDisposeFails
				? new InvalidOperationException("connection cleanup failure") : null;
			f.Logger.Failure = loggerFails ? new InvalidOperationException("logging failure") : null;

			var expectedCalls = new List<string> { OpenCall };
			var expectedLogs = new List<ExpectedLog>();

			if (useTransaction)
			{
				f.SetupTransactionDispose(sut, transactionFailure);
				expectedCalls.Add(BeginReadCommitted);
				expectedCalls.Add(DisposeTransactionCall);
				if (transactionFailure is not null)
				{
					expectedCalls.Add(LogCall("Dispose", "Transaction"));
					expectedLogs.Add(new ExpectedLog("Dispose", "Transaction", transactionFailure));
				}
			}

			f.SetupConnectionDispose(connectionFailure, sut);
			expectedCalls.Add(DisposeConnectionCall);
			if (connectionFailure is not null)
			{
				expectedCalls.Add(LogCall("Dispose", "Connection"));
				expectedLogs.Add(new ExpectedLog("Dispose", "Connection", connectionFailure));
			}

			// Act / Assert：初回は障害があっても両方の解放試行を完了する。
			Assert.Null(Record.Exception(sut.Dispose));
			f.AssertState(sut, useTransaction, activeTransaction: false);
			f.AssertReleaseSnapshots(useTransaction ? 2 : 1);
			f.VerifyCalls(expectedCalls.ToArray());
			f.AssertLogs(expectedLogs.ToArray());

			// 2回目は解放・ログ出力を追加実行しない。
			Assert.Null(Record.Exception(sut.Dispose));
			f.AssertState(sut, useTransaction, activeTransaction: false);

			// 両方の解放が失敗しても、論理状態は解放済みのままである。
			if (transactionDisposeFails && connectionDisposeFails)
			{
				AssertDisposedException(sut.Commit);
				AssertDisposedException(sut.Rollback);
			}

			f.AssertReleaseSnapshots(useTransaction ? 2 : 1);
			f.VerifyCalls(expectedCalls.ToArray());
			f.AssertLogs(expectedLogs.ToArray());
		}

		// 035、036：正常に Dispose した後の操作拒否。
		private static void VerifyOperationAfterDispose(bool commit)
		{
			// Arrange
			var f = new TestFixture();
			var sut = f.CreateSut(useTransaction: true);
			f.SetupTransactionDispose(sut);
			f.SetupConnectionDispose(sut: sut);
			sut.Dispose();
			f.AssertState(sut, useTransaction: true, activeTransaction: false);
			f.VerifyCalls(OpenCall, BeginReadCommitted, DisposeTransactionCall, DisposeConnectionCall);
			f.AssertLogs();

			Action operation = commit ? sut.Commit : sut.Rollback;

			// Act / Assert
			AssertDisposedException(operation);
			f.AssertState(sut, useTransaction: true, activeTransaction: false);
			f.AssertReleaseSnapshots(2);
			f.VerifyCalls(OpenCall, BeginReadCommitted, DisposeTransactionCall, DisposeConnectionCall);
			f.AssertLogs();
		}

		private static void AssertDisposedException(Action operation)
		{
			var actual = Assert.Throws<ObjectDisposedException>(operation);
			Assert.Equal("DataAccess", actual.ObjectName);
		}

		// 例外の元の送出箇所を識別する。throw ex によるスタックの消失も検出する。
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static void ThrowOriginal(Exception exception)
		{
			throw exception;
		}

		private static void AssertOriginalException(Exception expected, Exception actual)
		{
			Assert.Same(expected, actual);
			Assert.Contains(nameof(ThrowOriginal), actual.StackTrace ?? string.Empty);
		}

		private static string LogCall(string operation, string resource) => $"L.Log({operation},{resource})";

		private sealed record ExpectedLog(string Operation, string Resource, Exception Exception);

		private sealed class TestFixture
		{
			public Mock<IDbConnection> Connection { get; } = new(MockBehavior.Strict);
			public Mock<IDbTransaction> Transaction { get; } = new(MockBehavior.Strict);
			public RecordingLogger Logger { get; }
			private readonly List<string> _calls = new();
			private readonly List<IDbTransaction?> _releaseSnapshots = new();

			public TestFixture()
			{
				Logger = new RecordingLogger(_calls);
			}

			public SutDataAccess CreateSut(bool useTransaction)
			{
				SetupOpen();
				if (useTransaction)
					SetupBegin(IsolationLevel.ReadCommitted);

				var sut = useTransaction
					? new SutDataAccess(Connection.Object, Logger, useTransaction: true)
					: new SutDataAccess(Connection.Object, Logger);

				AssertState(sut, useTransaction, activeTransaction: useTransaction);
				if (useTransaction)
					VerifyCalls(OpenCall, BeginReadCommitted);
				else
					VerifyCalls(OpenCall);
				AssertLogs();
				return sut;
			}

			public void SetupOpen(Exception? failure = null)
			{
				Connection.Setup(c => c.Open()).Callback(() =>
				{
					_calls.Add(OpenCall);
					if (failure is not null)
						ThrowOriginal(failure);
				});
			}

			public void SetupBegin(IsolationLevel level, Exception? failure = null)
			{
				Connection.Setup(c => c.BeginTransaction(level)).Returns(() =>
				{
					_calls.Add($"C.BeginTransaction({level})");
					if (failure is not null)
						ThrowOriginal(failure);
					return Transaction.Object;
				});
			}

			public void SetupOperation(bool commit, Exception? failure = null)
			{
				void Invoke()
				{
					_calls.Add(commit ? CommitCall : RollbackCall);
					if (failure is not null)
						ThrowOriginal(failure);
				}

				if (commit)
					Transaction.Setup(t => t.Commit()).Callback(Invoke);
				else
					Transaction.Setup(t => t.Rollback()).Callback(Invoke);
			}

			public void SetupTransactionDispose(SutDataAccess sut, Exception? failure = null)
			{
				Transaction.Setup(t => t.Dispose()).Callback(() =>
				{
					_calls.Add(DisposeTransactionCall);
					// Assert は行わない。製品側で捕捉されないよう Act 後に検証する。
					_releaseSnapshots.Add(sut.DbTransaction);
					if (failure is not null)
						throw failure;
				});
			}

			public void SetupConnectionDispose(Exception? failure = null, SutDataAccess? sut = null)
			{
				Connection.Setup(c => c.Dispose()).Callback(() =>
				{
					_calls.Add(DisposeConnectionCall);
					if (sut is not null)
						_releaseSnapshots.Add(sut.DbTransaction);
					if (failure is not null)
						throw failure;
				});
			}

			public void AssertState(SutDataAccess sut, bool useTransaction, bool activeTransaction)
			{
				Assert.Same(Connection.Object, sut.DbConnection);
				Assert.Equal(useTransaction, sut.UseTransaction);
				if (activeTransaction)
					Assert.Same(Transaction.Object, sut.DbTransaction);
				else
					Assert.Null(sut.DbTransaction);
			}

			public void AssertReleaseSnapshots(int count)
			{
				Assert.Equal(count, _releaseSnapshots.Count);
				Assert.All(_releaseSnapshots, value => Assert.Null(value));
			}

			public void VerifyCalls(params string[] expected)
			{
				// 順序、回数、引数及び未想定の呼出しを全て確認する。
				Assert.Equal(expected, _calls.ToArray());

				Times Count(string call) => Times.Exactly(expected.Count(value => value == call));

				Connection.Verify(c => c.Open(), Count(OpenCall));
				Connection.Verify(c => c.BeginTransaction(IsolationLevel.ReadCommitted), Count(BeginReadCommitted));
				Connection.Verify(c => c.BeginTransaction(IsolationLevel.Serializable), Count(BeginSerializable));
				Connection.Verify(c => c.Dispose(), Count(DisposeConnectionCall));
				Transaction.Verify(t => t.Commit(), Count(CommitCall));
				Transaction.Verify(t => t.Rollback(), Count(RollbackCall));
				Transaction.Verify(t => t.Dispose(), Count(DisposeTransactionCall));

				Connection.VerifyNoOtherCalls();
				Transaction.VerifyNoOtherCalls();
			}

			public void AssertLogs(params ExpectedLog[] expected)
			{
				Assert.Equal(expected.Length, Logger.Entries.Count);

				for (var i = 0; i < expected.Length; i++)
				{
					var actual = Logger.Entries[i];
					var item = expected[i];

					Assert.Equal(LogLevel.Error, actual.Level);
					Assert.Same(item.Exception, actual.Exception);
					Assert.Equal(4, actual.State.Length);
					Assert.Equal("DataAccess", ReadString(actual, "Component"));
					Assert.Equal(item.Operation, ReadString(actual, "Operation"));
					Assert.Equal(item.Resource, ReadString(actual, "Resource"));
					Assert.Equal(CleanupLogTemplate, ReadString(actual, "{OriginalFormat}"));
				}
			}

			private static string ReadString(LogEntry entry, string key)
			{
				var field = Assert.Single(entry.State, pair => pair.Key == key); 
				return Assert.IsType<string>(field.Value);
			}
		}

		private sealed record LogEntry(
			LogLevel Level,
			Exception? Exception,
			KeyValuePair<string, object?>[] State);

		private sealed class RecordingLogger : ILogger
		{
			private readonly List<string> _calls;

			public List<LogEntry> Entries { get; } = new();
			public Exception? Failure { get; set; }

			public RecordingLogger(List<string> calls) => _calls = calls;

			public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

			public bool IsEnabled(LogLevel logLevel) => true;

			public void Log<TState>(
				LogLevel logLevel, EventId eventId, TState state, Exception? exception,
				Func<TState, Exception?, string> formatter)
			{
				var fields = state is IEnumerable<KeyValuePair<string, object?>> structured
					? structured.ToArray()
					: Array.Empty<KeyValuePair<string, object?>>();

				// 実際のログ要求を記録する。アサーションは Act 後に実行する。
				Entries.Add(new LogEntry(logLevel, exception, fields));
				var operation = fields.FirstOrDefault(pair => pair.Key == "Operation").Value as string;
				var resource = fields.FirstOrDefault(pair => pair.Key == "Resource").Value as string;
				_calls.Add(LogCall(operation ?? "<missing>", resource ?? "<missing>"));

				if (Failure is not null)
					throw Failure;
			}
		}
	}
}