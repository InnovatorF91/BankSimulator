using Microsoft.Extensions.Logging;
using Moq;
using ServerProject.Common;

namespace ServerProject.Tests.Common.Logger
{
	public class LoggerExtensionsTests
	{
		// UT-SV-LOGGER-001
		[Fact]
		public void LogStart_DefaultArguments_LogsInformationWithCallerName()
		{
			// Arrange
			var logger = new Mock<ILogger>(MockBehavior.Loose);

			// Act
			logger.Object.LogStart();

			// Assert
			AssertStartLog(
				logger,
				LogLevel.Information,
				nameof(LogStart_DefaultArguments_LogsInformationWithCallerName));
		}

		// UT-SV-LOGGER-002
		[Fact]
		public void LogStart_ExplicitArguments_LogsSpecifiedLevelAndOperation()
		{
			// Arrange
			var logger = new Mock<ILogger>(MockBehavior.Loose);

			// Act
			logger.Object.LogStart(level: LogLevel.Warning, operation: "Deposit");

			// Assert
			AssertStartLog(logger, LogLevel.Warning, "Deposit");
		}

		// UT-SV-LOGGER-003
		[Fact]
		public void LogEnd_CompletedWithDefaultArguments_LogsInformationAndCallerName()
		{
			// Arrange
			var logger = new Mock<ILogger>(MockBehavior.Loose);

			// Act
			logger.Object.LogEnd(LogOutcome.Completed, 0L);

			// Assert
			AssertEndLog(
				logger,
				LogLevel.Information,
				nameof(LogEnd_CompletedWithDefaultArguments_LogsInformationAndCallerName),
				LogOutcome.Completed,
				0L,
				null);
		}

		// UT-SV-LOGGER-004
		[Fact]
		public void LogEnd_RejectedWithExplicitArguments_LogsStructuredState()
		{
			// Arrange
			var logger = new Mock<ILogger>(MockBehavior.Loose);

			// Act
			logger.Object.LogEnd(LogOutcome.Rejected, 125L, errorCode: 2002, level: LogLevel.Warning, operation: "Withdraw");

			// Assert
			AssertEndLog(logger, LogLevel.Warning, "Withdraw", LogOutcome.Rejected, 125L, 2002);
		}

		// UT-SV-LOGGER-005
		[Fact]
		public void LogEnd_FailedWithExplicitArguments_LogsStructuredState()
		{
			// Arrange
			var logger = new Mock<ILogger>(MockBehavior.Loose);

			// Act
			logger.Object.LogEnd(LogOutcome.Failed, 250L, errorCode: 2999, level: LogLevel.Error, operation: "Transfer");

			// Assert
			AssertEndLog(logger, LogLevel.Error, "Transfer", LogOutcome.Failed, 250L, 2999);
		}

		private static IReadOnlyDictionary<string, object?> AssertLog(
			Mock<ILogger> logger,
			LogLevel expectedLevel)
		{
			// ILogger.Log<TState> の呼出し回数及び共通引数を確認する。
			var invocation = Assert.Single(	logger.Invocations,	x => x.Method.Name == nameof(ILogger.Log));

			Assert.Equal(expectedLevel, Assert.IsType<LogLevel>(invocation.Arguments[0]));
			Assert.Equal(0, Assert.IsType<EventId>(invocation.Arguments[1]).Id);
			Assert.Null(invocation.Arguments[3]);

			// ログの内部状態型及びキーの順序には依存しない。
			var state = Assert.IsAssignableFrom<IReadOnlyList<KeyValuePair<string, object?>>>(
				invocation.Arguments[2]);

			return state.ToDictionary(x => x.Key, x => x.Value);
		}

		private static void AssertStartLog(
			Mock<ILogger> logger,
			LogLevel expectedLevel,
			string expectedOperation)
		{
			var state = AssertLog(logger, expectedLevel);

			AssertStateValue(state, "{OriginalFormat}", "START {Operation}");
			AssertStateValue(state, "Operation", expectedOperation);

			Assert.False(state.ContainsKey("Outcome"));
			Assert.False(state.ContainsKey("ElapsedMilliseconds"));
			Assert.False(state.ContainsKey("ErrorCode"));
		}

		private static void AssertEndLog(
			Mock<ILogger> logger,
			LogLevel expectedLevel,
			string expectedOperation,
			LogOutcome expectedOutcome,
			long expectedElapsedMilliseconds,
			int? expectedErrorCode)
		{
			var state = AssertLog(logger, expectedLevel);

			AssertStateValue(
				state,
				"{OriginalFormat}",
				"END {Operation} {Outcome} ElapsedMilliseconds={ElapsedMilliseconds} ErrorCode={ErrorCode}");

			AssertStateValue(state, "Operation", expectedOperation);
			AssertStateValue(state, "Outcome", expectedOutcome);
			AssertStateValue(state, "ElapsedMilliseconds", expectedElapsedMilliseconds);

			// null の場合も ErrorCode キー自体が存在することを確認する。
			Assert.True(state.TryGetValue("ErrorCode", out var actualErrorCode));

			if (expectedErrorCode.HasValue)
			{
				Assert.Equal(expectedErrorCode.Value, Assert.IsType<int>(actualErrorCode));
			}
			else
			{
				Assert.Null(actualErrorCode);
			}
		}

		private static void AssertStateValue<T>(
			IReadOnlyDictionary<string, object?> state,
			string key,
			T expectedValue)
		{
			Assert.True(state.TryGetValue(key, out var actualValue), $"キーが存在しません: {key}");
			Assert.Equal(expectedValue, Assert.IsType<T>(actualValue));
		}
	}
}