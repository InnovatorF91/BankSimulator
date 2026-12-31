using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using Moq;
using ServerProject.Common;
using System.Collections.Concurrent;
using System.Globalization;

namespace ServerProject.Tests.Common.Email
{
	public class SmtpEmailSenderTests
	{
		private const string Host = "smtp.example.test";
		private const string User = "ut-user@example.test";
		private const string Password = "UT-fake-password";
		private const string FromEmail = "support@example.test";
		private const string FromName = "Bank サポート";
		private const string Recipient = "recipient@example.test";
		private const string Token = "UT-reset-Token_A1-9";
		private const string Recipient2 = "second@example.test";
		private const string Token2 = "UT-reset-Token_B2-8";
		private const string Accepted = "250 UT accepted";
		private const string LogTemplate =
			"SMTP client cleanup failed. Operation={Operation}, ExceptionType={ExceptionType}";

		private static readonly DateTime ExpiresAt =
			new(2026, 12, 31, 23, 59, 58, 123, DateTimeKind.Utc);
		private static readonly DateTime ExpiresAt2 =
			new(2027, 1, 1, 0, 1, 2, 456, DateTimeKind.Utc);

		private static readonly TimeSpan WaitLimit = TimeSpan.FromSeconds(10);

		private const string F = "Factory";
		private const string C = "Connect";
		private const string A = "Authenticate";
		private const string S = "Send";
		private const string I = "IsConnected";
		private const string D = "Disconnect";
		private const string X = "Dispose";
		private const string Wd = "Warning:Disconnect";
		private const string Wx = "Warning:Dispose";

		private static readonly string[] Normal = [F, C, A, S, I, D, X];
		private static readonly string[] NoAuth = [F, C, S, I, D, X];

		// 仕様書の全41件と個別 Fact を1対1で対応させる。

		// UT-SV-SMTP-001
		[Fact]
		public void Constructor_ValidDependencies_DoesNotCreateClient()
		{
			var f = new Fixture();
			f.AssertCalls();
			f.AssertLogs();
		}

		// UT-SV-SMTP-002
		[Fact]
		public void Constructor_NullOptions_ThrowsArgumentNullException()
		{
			var f = new Fixture();
			var actual = Assert.Throws<ArgumentNullException>(
				() => new SmtpEmailSender(null!, f.Factory, f.Logger));

			Assert.Equal("smtpOption", actual.ParamName);
			f.AssertCalls();
			f.AssertLogs();
		}

		// UT-SV-SMTP-003
		[Fact]
		public void Constructor_NullFactory_ThrowsArgumentNullException()
		{
			var f = new Fixture();
			var actual = Assert.Throws<ArgumentNullException>(
				() => new SmtpEmailSender(f.Options, null!, f.Logger));

			Assert.Equal("smtpClientFactory", actual.ParamName);
			f.AssertCalls();
			f.AssertLogs();
		}

		// UT-SV-SMTP-004
		[Fact]
		public void Constructor_NullLogger_ThrowsArgumentNullException()
		{
			var f = new Fixture();
			var actual = Assert.Throws<ArgumentNullException>(
				() => new SmtpEmailSender(f.Options, f.Factory, null!));

			Assert.Equal("logger", actual.ParamName);
			f.AssertCalls();
			f.AssertLogs();
		}

		// UT-SV-SMTP-005
		[Fact]
		public async Task SendResetPasswordEmailAsync_ValidOptions_SendsExactMessage()
		{
			var f = new Fixture();
			f.Client.Configure(f.Settings, Normal, SecureSocketOptions.StartTls);
			var previous = CultureInfo.CurrentCulture;
			try
			{
				CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
				await f.RunAsync();
			}
			finally
			{
				CultureInfo.CurrentCulture = previous;
			}

			AssertMessage(Assert.Single(f.Client.Messages), Recipient, Token, "2026-12-31 23:59:58");
			f.AssertCalls(Normal);
			f.AssertLogs();
		}

		// UT-SV-SMTP-006
		[Fact]
		public Task SendResetPasswordEmailAsync_EncryptedPort465_UsesSslOnConnect() =>
			AssertConnectionModeAsync(465, true, SecureSocketOptions.SslOnConnect);

		// UT-SV-SMTP-007
		[Fact]
		public Task SendResetPasswordEmailAsync_EncryptedOtherPort_UsesStartTls() =>
			AssertConnectionModeAsync(2525, true, SecureSocketOptions.StartTls);

		// UT-SV-SMTP-008
		[Fact]
		public Task SendResetPasswordEmailAsync_UnencryptedPort25_UsesNone() =>
			AssertConnectionModeAsync(25, false, SecureSocketOptions.None);

		// UT-SV-SMTP-009
		[Fact]
		public Task SendResetPasswordEmailAsync_UnencryptedPort465_UsesNone() =>
			AssertConnectionModeAsync(465, false, SecureSocketOptions.None);

		// UT-SV-SMTP-010
		[Fact]
		public Task SendResetPasswordEmailAsync_NullUserName_SkipsAuthentication() =>
			AssertAuthenticationAsync(NewSettings(userName: null!), false);

		// UT-SV-SMTP-011
		[Fact]
		public Task SendResetPasswordEmailAsync_DefaultEmptyUserName_SkipsAuthentication()
		{
			// UserName を設定せず、実 Option インスタンスの初期値を利用する。
			var settings = new SmtpOption
			{
				Host = Host,
				Port = 587,
				Password = Password,
				FromEmail = FromEmail,
				FromName = FromName,
				EnableSsl = true
			};
			return AssertAuthenticationAsync(settings, false);
		}

		// UT-SV-SMTP-012
		[Fact]
		public Task SendResetPasswordEmailAsync_WhitespaceUserName_SkipsAuthentication() =>
			AssertAuthenticationAsync(NewSettings(userName: " \t\r\n"), false);

		// UT-SV-SMTP-013
		[Fact]
		public Task SendResetPasswordEmailAsync_UserNameWithWhitespace_PassesOriginalCredentials() =>
			AssertAuthenticationAsync(
				NewSettings(userName: " user@example.test ", password: " " + Password + " "), true);

		// UT-SV-SMTP-014
		[Fact]
		public Task SendResetPasswordEmailAsync_EmptyPasswordWithUserName_StillAuthenticates() =>
			AssertAuthenticationAsync(NewSettings(password: string.Empty), true);

		// UT-SV-SMTP-015
		[Fact]
		public async Task SendResetPasswordEmailAsync_MultipleCalls_UseDistinctClientsAndMessages()
		{
			var f = new Fixture(twoClients: true);
			var second = f.SecondClient ?? throw new InvalidOperationException("Missing fixture client.");
			f.Client.Configure(f.Settings, Normal, SecureSocketOptions.StartTls);
			second.Configure(f.Settings, Normal, SecureSocketOptions.StartTls);

			var previous = CultureInfo.CurrentCulture;
			try
			{
				CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
				await f.RunAsync();
				await f.Sut.SendResetPasswordEmailAsync(Recipient2, Token2, ExpiresAt2);
			}
			finally
			{
				CultureInfo.CurrentCulture = previous;
			}

			Assert.NotSame(f.Client.Mock.Object, second.Mock.Object);
			var firstMessage = Assert.Single(f.Client.Messages);
			var secondMessage = Assert.Single(second.Messages);
			Assert.NotSame(firstMessage, secondMessage);
			AssertMessage(firstMessage, Recipient, Token, "2026-12-31 23:59:58");
			AssertMessage(secondMessage, Recipient2, Token2, "2027-01-01 00:01:02");

			f.AssertCalls([.. Normal, .. Normal.Select(call => second.Prefix + call)]);
			f.AssertLogs();
		}

		// UT-SV-SMTP-016
		[Fact]
		public async Task SendResetPasswordEmailAsync_InvalidRecipient_ThrowsBeforeCreatingClient()
		{
			var f = new Fixture();

			await Assert.ThrowsAsync<ParseException>(
				() => f.Sut.SendResetPasswordEmailAsync("<", Token, ExpiresAt));

			f.AssertCalls();
			f.AssertLogs();
		}

		// UT-SV-SMTP-017
		[Fact]
		public async Task SendResetPasswordEmailAsync_NullRecipient_ThrowsBeforeCreatingClient()
		{
			var f = new Fixture();

			await Assert.ThrowsAsync<ArgumentNullException>(
				() => f.Sut.SendResetPasswordEmailAsync(null!, Token, ExpiresAt));

			f.AssertCalls();
			f.AssertLogs();
		}

		// UT-SV-SMTP-018
		[Fact]
		public async Task SendResetPasswordEmailAsync_FactoryThrows_PropagatesOriginal()
		{
			var f = new Fixture();
			var error = new InvalidOperationException("fixture factory");
			f.FactoryFailure = error;

			Assert.Same(error, await Record.ExceptionAsync(f.RunAsync));
			f.AssertCalls(F);
			f.AssertLogs();
		}

		// UT-SV-SMTP-019
		[Fact]
		public Task SendResetPasswordEmailAsync_ConnectFailureWhenDisconnected_DisposesAndRethrows() =>
			AssertPrimaryFailureAsync(C, connected: false, calls: [F, C, I, X]);

		// UT-SV-SMTP-020
		[Fact]
		public Task SendResetPasswordEmailAsync_ConnectThrowsWhenConnected_DisconnectsAndRethrows() =>
			AssertPrimaryFailureAsync(C, connected: true, calls: [F, C, I, D, X], synchronous: true);

		// UT-SV-SMTP-021
		[Fact]
		public Task SendResetPasswordEmailAsync_AuthenticationFails_PropagatesOriginal() =>
			AssertPrimaryFailureAsync(A, connected: true, calls: [F, C, A, I, D, X]);

		// UT-SV-SMTP-022
		[Fact]
		public Task SendResetPasswordEmailAsync_SendFailureWhenConnected_PropagatesOriginal() =>
			AssertPrimaryFailureAsync(S, connected: true, calls: Normal);

		// UT-SV-SMTP-023
		[Fact]
		public Task SendResetPasswordEmailAsync_SendFailureWhenDisconnected_SkipsDisconnect() =>
			AssertPrimaryFailureAsync(S, connected: false, calls: [F, C, A, S, I, X]);

		// UT-SV-SMTP-024
		[Fact]
		public async Task SendResetPasswordEmailAsync_SendCanceled_PropagatesCancellation()
		{
			var f = new Fixture();
			var token = new CancellationToken(canceled: true);
			f.Client.Configure(f.Settings, Normal, SecureSocketOptions.StartTls,
				sendCancellation: token);

			var task = f.RunAsync();
			var actual = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);

			Assert.Equal(token, actual.CancellationToken);
			Assert.True(task.IsCanceled);
			f.AssertCalls(Normal);
			f.AssertLogs();
		}

		// UT-SV-SMTP-025
		[Fact]
		public Task SendResetPasswordEmailAsync_ConnectPending_AwaitsBeforeAuthentication() =>
			AssertPendingAsync(C, [F, C]);

		// UT-SV-SMTP-026
		[Fact]
		public Task SendResetPasswordEmailAsync_AuthenticationPending_AwaitsBeforeSend() =>
			AssertPendingAsync(A, [F, C, A]);

		// UT-SV-SMTP-027
		[Fact]
		public Task SendResetPasswordEmailAsync_SendPending_AwaitsBeforeCleanup() =>
			AssertPendingAsync(S, [F, C, A, S]);

		// UT-SV-SMTP-028
		[Fact]
		public Task SendResetPasswordEmailAsync_DisconnectPending_AwaitsBeforeDispose() =>
			AssertPendingAsync(D, [F, C, A, S, I, D]);

		// UT-SV-SMTP-029
		[Fact]
		public Task SendResetPasswordEmailAsync_SuccessDisconnectFailure_PreservesSuccess() =>
			AssertCleanupAsync([F, C, A, S, I, D, Wd, X], disconnectFails: true);

		// UT-SV-SMTP-030
		[Fact]
		public Task SendResetPasswordEmailAsync_SuccessDisposeFailure_PreservesSuccess() =>
			AssertCleanupAsync([F, C, A, S, I, D, X, Wx], disposeFails: true);

		// UT-SV-SMTP-031
		[Fact]
		public Task SendResetPasswordEmailAsync_SuccessBothCleanupFailures_PreservesSuccess() =>
			AssertCleanupAsync([F, C, A, S, I, D, Wd, X, Wx],
				disconnectFails: true, disposeFails: true);

		// UT-SV-SMTP-032
		[Fact]
		public Task SendResetPasswordEmailAsync_SuccessDisconnectAndLoggerFailure_StillDisposes() =>
			AssertCleanupAsync([F, C, A, S, I, D, Wd, X],
				disconnectFails: true, loggerFails: true);

		// UT-SV-SMTP-033
		[Fact]
		public Task SendResetPasswordEmailAsync_SuccessDisposeAndLoggerFailure_PreservesSuccess() =>
			AssertCleanupAsync([F, C, A, S, I, D, X, Wx],
				disposeFails: true, loggerFails: true);

		// UT-SV-SMTP-034
		[Fact]
		public Task SendResetPasswordEmailAsync_SuccessBothCleanupAndLoggerFailures_PreservesSuccess() =>
			AssertCleanupAsync([F, C, A, S, I, D, Wd, X, Wx],
				disconnectFails: true, disposeFails: true, loggerFails: true);

		// UT-SV-SMTP-035
		[Fact]
		public Task SendResetPasswordEmailAsync_ConnectDisposeAndLoggerFailure_PreservesOriginal() =>
			AssertCleanupAsync([F, C, I, X, Wx],
				primaryPhase: C, connected: false, disposeFails: true, loggerFails: true);

		// UT-SV-SMTP-036
		[Fact]
		public Task SendResetPasswordEmailAsync_AuthenticationDisconnectAndLoggerFailure_PreservesOriginal() =>
			AssertCleanupAsync([F, C, A, I, D, Wd, X],
				primaryPhase: A, disconnectFails: true, loggerFails: true);

		// UT-SV-SMTP-037
		[Fact]
		public Task SendResetPasswordEmailAsync_SendAndDisconnectFailure_PreservesOriginal() =>
			AssertCleanupAsync([F, C, A, S, I, D, Wd, X],
				primaryPhase: S, disconnectFails: true);

		// UT-SV-SMTP-038
		[Fact]
		public Task SendResetPasswordEmailAsync_SendAndDisposeFailure_PreservesOriginal() =>
			AssertCleanupAsync([F, C, A, S, I, D, X, Wx],
				primaryPhase: S, disposeFails: true);

		// UT-SV-SMTP-039
		[Fact]
		public Task SendResetPasswordEmailAsync_SendBothCleanupAndLoggerFailures_PreservesOriginal() =>
			AssertCleanupAsync([F, C, A, S, I, D, Wd, X, Wx],
				primaryPhase: S, disconnectFails: true, disposeFails: true, loggerFails: true);

		// UT-SV-SMTP-040
		[Fact]
		public Task SendResetPasswordEmailAsync_SuccessIsConnectedFailure_StillDisposes() =>
			AssertCleanupAsync([F, C, A, S, I, Wd, X], stateFails: true);

		// UT-SV-SMTP-041
		[Fact]
		public Task SendResetPasswordEmailAsync_SendIsConnectedAndLoggerFailure_PreservesOriginal() =>
			AssertCleanupAsync([F, C, A, S, I, Wd, X],
				primaryPhase: S, stateFails: true, loggerFails: true);

		// 共通 Arrange / Act / Assert

		private static SmtpOption NewSettings(
			int port = 587,
			bool enableSsl = true,
			string userName = User,
			string password = Password) => new()
			{
				Host = Host,
				Port = port,
				UserName = userName,
				Password = password,
				FromEmail = FromEmail,
				FromName = FromName,
				EnableSsl = enableSsl
			};

		private static async Task AssertConnectionModeAsync(
			int port, bool enableSsl, SecureSocketOptions expected)
		{
			var f = new Fixture(NewSettings(port, enableSsl));
			f.Client.Configure(f.Settings, Normal, expected);

			await f.RunAsync();

			f.AssertCalls(Normal);
			f.AssertLogs();
		}

		private static async Task AssertAuthenticationAsync(SmtpOption settings, bool authenticate)
		{
			// 認証するか否かは各ケースの期待値から指定し、製品の分岐条件を再実装しない。
			var f = new Fixture(settings);
			var calls = authenticate ? Normal : NoAuth;
			f.Client.Configure(f.Settings, calls, SecureSocketOptions.StartTls);

			await f.RunAsync();

			f.AssertCalls(calls);
			f.AssertLogs();
		}

		private static async Task AssertPrimaryFailureAsync(
			string phase, bool connected, string[] calls, bool synchronous = false)
		{
			var f = new Fixture();
			var original = NewPrimaryFailure(phase);
			f.Client.Configure(
				f.Settings, calls, SecureSocketOptions.StartTls,
				connected: connected, primaryPhase: phase, primaryFailure: original,
				synchronousPrimaryFailure: synchronous);

			Assert.Same(original, await Record.ExceptionAsync(f.RunAsync));

			f.AssertCalls(calls);
			f.AssertLogs();
		}

		private static Exception NewPrimaryFailure(string phase) => phase switch
		{
			C => new IOException("fixture connect"),
			A => new InvalidOperationException("fixture authenticate"),
			S => new IOException("fixture send"),
			_ => throw new ArgumentOutOfRangeException(nameof(phase))
		};

		private static async Task AssertPendingAsync(string phase, string[] beforeCompletion)
		{
			var f = new Fixture();
			var gate = new OperationGate(phase);
			f.Client.Configure(f.Settings, Normal, SecureSocketOptions.StartTls, gate: gate);

			var task = f.RunAsync();
			try
			{
				await gate.Started.Task.WaitAsync(WaitLimit);
				Assert.False(task.IsCompleted);
				// 未完了時点ではモック検証を確定せず、操作順序のスナップショットを確認する。
				Assert.Equal(beforeCompletion, f.Calls.ToArray());
				f.AssertLogs();
			}
			finally
			{
				gate.Release();
			}

			await task.WaitAsync(WaitLimit);
			f.AssertCalls(Normal);
			f.AssertLogs();
		}

		private static async Task AssertCleanupAsync(
			string[] calls,
			string? primaryPhase = null,
			bool connected = true,
			bool disconnectFails = false,
			bool disposeFails = false,
			bool stateFails = false,
			bool loggerFails = false)
		{
			var f = new Fixture();
			var original = primaryPhase is null ? null : NewPrimaryFailure(primaryPhase);
			// ダミーのトークン・メール・認証情報を例外 Message に含め、ログへの漏えいを検出する。
			const string sensitive = Recipient + " " + Token + " " + Password + " " + User;
			var disconnectError = disconnectFails ? new IOException("disconnect " + sensitive) : null;
			var disposeError = disposeFails ? new ObjectDisposedException("fixture client", "dispose " + sensitive) : null;
			var stateError = stateFails ? new InvalidOperationException("state " + sensitive) : null;
			if (loggerFails)
				f.Logger.Failure = new InvalidOperationException("logger " + sensitive);

			f.Client.Configure(
				f.Settings, calls, SecureSocketOptions.StartTls,
				connected: connected, primaryPhase: primaryPhase, primaryFailure: original,
				disconnectFailure: disconnectError, disposeFailure: disposeError, stateFailure: stateError);

			if (original is null)
				await f.RunAsync();
			else
				Assert.Same(original, await Record.ExceptionAsync(f.RunAsync));

			f.AssertCalls(calls);

			var expected = new List<ExpectedLog>();
			if (stateError is not null)
				expected.Add(new ExpectedLog("Disconnect", stateError));
			if (disconnectError is not null)
				expected.Add(new ExpectedLog("Disconnect", disconnectError));
			if (disposeError is not null)
				expected.Add(new ExpectedLog("Dispose", disposeError));
			f.AssertLogs(expected.ToArray());
		}

		private static void AssertMessage(
			MimeMessage message, string recipient, string token, string expectedExpiry)
		{
			var from = Assert.IsType<MailboxAddress>(Assert.Single(message.From));
			Assert.Equal(FromName, from.Name);
			Assert.Equal(FromEmail, from.Address);
			var to = Assert.IsType<MailboxAddress>(Assert.Single(message.To));
			Assert.Equal(recipient, to.Address);
			Assert.Empty(message.Cc);
			Assert.Empty(message.Bcc);
			Assert.Equal("BankSimulator - Password Reset", message.Subject);
			Assert.Null(message.HtmlBody);

			var expected = string.Join("\n",
				"You requested to reset your password.",
				"",
				"                Reset Token:",
				"                " + token,
				"",
				"                This token will expire at:",
				"                " + expectedExpiry,
				"",
				"                If you did not request this, please ignore this email.");
			var body = Assert.IsType<string>(message.TextBody);
			// 改行コードだけを正規化し、空白・空行・末尾を Trim しない。
			Assert.Equal(expected, body.Replace("\r\n", "\n"));
		}

		private sealed class Fixture
		{
			private readonly Queue<ClientDouble> _clients = new();

			public ConcurrentQueue<string> Calls { get; } = new();
			public SmtpOption Settings { get; }
			public IOptions<SmtpOption> Options { get; }
			public ClientDouble Client { get; }
			public ClientDouble? SecondClient { get; }
			public RecordingLogger Logger { get; }
			public Func<ISmtpClient> Factory { get; }
			public SmtpEmailSender Sut { get; }
			public Exception? FactoryFailure { get; set; }

			public Fixture(SmtpOption? settings = null, bool twoClients = false)
			{
				Settings = settings ?? NewSettings();
				Options = Microsoft.Extensions.Options.Options.Create(Settings);
				Client = new ClientDouble(Calls, "");
				_clients.Enqueue(Client);
				if (twoClients)
				{
					var second = new ClientDouble(Calls, "2:");
					SecondClient = second;
					_clients.Enqueue(second);
				}
				Logger = new RecordingLogger(Calls);
				Factory = CreateClient;
				Sut = new SmtpEmailSender(Options, Factory, Logger);
			}

			private ISmtpClient CreateClient()
			{
				if (FactoryFailure is not null)
				{
					Calls.Enqueue(F);
					throw FactoryFailure;
				}
				if (!_clients.TryDequeue(out var client))
				{
					Calls.Enqueue("UnexpectedFactory");
					throw new InvalidOperationException("Unexpected SMTP client creation.");
				}
				Calls.Enqueue(client.Prefix + F);
				return client.Mock.Object;
			}

			public Task RunAsync() => Sut.SendResetPasswordEmailAsync(Recipient, Token, ExpiresAt);

			public void AssertCalls(params string[] expected)
			{
				Assert.Equal(expected, Calls.ToArray());
				Client.VerifyCalls();
				SecondClient?.VerifyCalls();
			}

			public void AssertLogs(params ExpectedLog[] expected)
			{
				var actual = Logger.Entries.ToArray();
				Assert.Equal(expected.Length, actual.Length);
				for (var i = 0; i < expected.Length; i++)
				{
					var entry = actual[i];
					var item = expected[i];
					Assert.Equal(LogLevel.Warning, entry.Level);
					Assert.Null(entry.Exception);
					Assert.Equal(item.Operation, ReadString(entry, "Operation"));
					Assert.Equal(item.Error.GetType().Name, ReadString(entry, "ExceptionType"));
					Assert.Equal(LogTemplate, ReadString(entry, "{OriginalFormat}"));
					Assert.Equal(new[] { "ExceptionType", "Operation", "{OriginalFormat}" },
						entry.State.Select(pair => pair.Key).OrderBy(key => key, StringComparer.Ordinal).ToArray());
					Assert.Equal(
						$"SMTP client cleanup failed. Operation={item.Operation}, ExceptionType={item.Error.GetType().Name}",
						entry.Message);

					foreach (var forbidden in new[]
					{
						item.Error.Message, Recipient, Recipient2, FromEmail, Token, Token2, Password, User
					})
					{
						Assert.DoesNotContain(forbidden, entry.Message, StringComparison.Ordinal);
						foreach (var pair in entry.State)
							Assert.DoesNotContain(forbidden, pair.Value?.ToString() ?? string.Empty, StringComparison.Ordinal);
					}
				}
			}

			private static string ReadString(LogEntry entry, string key)
			{
				var field = Assert.Single(entry.State, pair => pair.Key == key);
				return Assert.IsType<string>(field.Value);
			}
		}

		// ケース側が指定した明示的な期待経路だけを設定する。
		// strict mock の想定外呼出しが後処理で捕捉されても VerifyNoOtherCalls で検出する。
		private sealed class ClientDouble
		{
			private readonly ConcurrentQueue<string> _calls;

			public string Prefix { get; }
			public Mock<ISmtpClient> Mock { get; } = new(MockBehavior.Strict);
			public ConcurrentQueue<MimeMessage> Messages { get; } = new();

			public ClientDouble(ConcurrentQueue<string> calls, string prefix)
			{
				_calls = calls;
				Prefix = prefix;
			}

			public void Configure(
				SmtpOption settings,
				string[] expectedCalls,
				SecureSocketOptions mode,
				bool connected = true,
				string? primaryPhase = null,
				Exception? primaryFailure = null,
				bool synchronousPrimaryFailure = false,
				CancellationToken? sendCancellation = null,
				Exception? disconnectFailure = null,
				Exception? disposeFailure = null,
				Exception? stateFailure = null,
				OperationGate? gate = null)
			{
				// 引数を Arrange 時点で固定し、呼出し時に設定値が変更されても検出可能にする。
				var host = settings.Host;
				var port = settings.Port;
				var user = settings.UserName;
				var password = settings.Password;

				if (expectedCalls.Contains(C))
				{
					Mock.Setup(m => m.ConnectAsync(host, port, mode, CancellationToken.None))
						.Returns(() => TaskFor(C, primaryPhase == C ? primaryFailure : null,
							synchronousPrimaryFailure, gate))
						.Verifiable();
				}

				if (expectedCalls.Contains(A))
				{
					Mock.Setup(m => m.AuthenticateAsync(user, password, CancellationToken.None))
						.Returns(() => TaskFor(A, primaryPhase == A ? primaryFailure : null,
							synchronousPrimaryFailure, gate))
						.Verifiable();
				}

				if (expectedCalls.Contains(S))
				{
					Mock.Setup(m => m.SendAsync(It.IsAny<MimeMessage>(), CancellationToken.None, null))
						.Callback<MimeMessage, CancellationToken, MailKit.ITransferProgress?>(
							(message, _, _) =>
							{
								Messages.Enqueue(message);
								Record(S);
							})
						.Returns(() =>
						{
							if (sendCancellation is CancellationToken canceled)
								return Task.FromCanceled<string>(canceled);
							if (primaryPhase == S && primaryFailure is not null)
								return Task.FromException<string>(primaryFailure);
							if (gate is not null && gate.Phase == S)
								return gate.StartSend();
							return Task.FromResult(Accepted);
						})
						.Verifiable();
				}

				if (expectedCalls.Contains(I))
				{
					Mock.SetupGet(m => m.IsConnected)
						.Returns(() =>
						{
							Record(I);
							if (stateFailure is not null)
								throw stateFailure;
							return connected;
						})
						.Verifiable();
				}

				if (expectedCalls.Contains(D))
				{
					Mock.Setup(m => m.DisconnectAsync(true, CancellationToken.None))
						.Returns(() => TaskFor(D, disconnectFailure, false, gate))
						.Verifiable();
				}

				if (expectedCalls.Contains(X))
				{
					Mock.Setup(m => m.Dispose())
						.Callback(() =>
						{
							Record(X);
							if (disposeFailure is not null)
								throw disposeFailure;
						})
						.Verifiable();
				}
			}

			private Task TaskFor(string call, Exception? error, bool synchronous, OperationGate? gate)
			{
				Record(call);
				if (error is not null)
				{
					if (synchronous)
						throw error;
					return Task.FromException(error);
				}
				return gate is not null && gate.Phase == call ? gate.StartVoid() : Task.CompletedTask;
			}

			private void Record(string call) => _calls.Enqueue(Prefix + call);

			public void VerifyCalls()
			{
				// 各 Verifiable 設定の実行と全想定外呼出しの不存在を検証。
				// 正確な回数・順序は Fixture.AssertCalls の全記録との完全一致で確認。
				Mock.Verify();
				Mock.VerifyNoOtherCalls();
			}
		}

		private sealed class OperationGate
		{
			private readonly TaskCompletionSource<bool> _completion =
				new(TaskCreationOptions.RunContinuationsAsynchronously);
			private readonly TaskCompletionSource<string> _sendCompletion =
				new(TaskCreationOptions.RunContinuationsAsynchronously);

			public string Phase { get; }
			public TaskCompletionSource<bool> Started { get; } =
				new(TaskCreationOptions.RunContinuationsAsynchronously);

			public OperationGate(string phase) => Phase = phase;

			public Task StartVoid()
			{
				Started.TrySetResult(true);
				return _completion.Task;
			}

			public Task<string> StartSend()
			{
				Started.TrySetResult(true);
				return _sendCompletion.Task;
			}

			public void Release()
			{
				_completion.TrySetResult(true);
				_sendCompletion.TrySetResult(Accepted);
			}
		}

		private sealed record ExpectedLog(string Operation, Exception Error);

		private sealed record LogEntry(
			LogLevel Level, Exception? Exception, string Message,
			KeyValuePair<string, object?>[] State);

		private sealed class RecordingLogger : ILogger<SmtpEmailSender>
		{
			private readonly ConcurrentQueue<string> _calls;

			public ConcurrentQueue<LogEntry> Entries { get; } = new();
			public Exception? Failure { get; set; }

			public RecordingLogger(ConcurrentQueue<string> calls) => _calls = calls;

			public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

			public bool IsEnabled(LogLevel logLevel) => true;

			public void Log<TState>(
				LogLevel logLevel,
				EventId eventId,
				TState state,
				Exception? exception,
				Func<TState, Exception?, string> formatter)
			{
				var fields = state is IEnumerable<KeyValuePair<string, object?>> structured
					? structured.ToArray()
					: Array.Empty<KeyValuePair<string, object?>>();
				var operation = fields.FirstOrDefault(pair => pair.Key == "Operation").Value;
				// Assert を行わず、実際のログ試行を例外送出前に記録。
				_calls.Enqueue("Warning:" + (operation?.ToString() ?? "(missing)"));
				Entries.Enqueue(new LogEntry(logLevel, exception, formatter(state, exception), fields));
				if (Failure is not null)
					throw Failure;
			}
		}
	}
}