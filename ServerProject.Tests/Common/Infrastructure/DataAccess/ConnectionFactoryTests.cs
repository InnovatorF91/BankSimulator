using System.Data;
using Microsoft.Extensions.Configuration;
using Npgsql;
using ServerProject.Common;

namespace ServerProject.Tests.Common.Infrastructure.DataAccess
{
	public class ConnectionFactoryTests
	{
		private const string BankingKey = "ConnectionStrings:Bankingdb";
		private const string OtherKey = "ConnectionStrings:Otherdb";
		private const string S1 = "Host=localhost;Port=5432;Database=ut_bank_a;Username=ut_user_a";
		private const string S2 = "Host=localhost;Port=5433;Database=ut_bank_b;Username=ut_user_b";

		// UT-SV-CONNFACT-001
		[Fact]
		public void Constructor_ValidConfiguration_ReturnsClosedNpgsqlConnection()
		{
			// Arrange
			var configuration = CreateConfiguration(S1);
			using var cleanup = configuration as IDisposable;

			// Act
			var sut = new ConnectionFactory(configuration);
			using var connection = sut.GetConnection();

			// Assert
			AssertClosedConnection(connection, S1);
		}

		// UT-SV-CONNFACT-002
		[Fact]
		public void GetConnection_MultipleCalls_ReturnsDistinctClosedConnections()
		{
			// Arrange
			var configuration = CreateConfiguration(S1);
			using var cleanup = configuration as IDisposable;
			var sut = new ConnectionFactory(configuration);

			// Act
			using var first = sut.GetConnection();
			using var second = sut.GetConnection();

			// Assert
			AssertClosedConnection(first, S1);
			AssertClosedConnection(second, S1);
			Assert.NotSame(first, second);
		}

		// UT-SV-CONNFACT-003
		[Fact]
		public void GetConnection_ConfigurationChangedAfterConstruction_UsesOriginalValue()
		{
			// Arrange
			var configuration = CreateConfiguration(S1);
			using var cleanup = configuration as IDisposable;
			var sut = new ConnectionFactory(configuration);
			configuration[BankingKey] = S2;
			Assert.Equal(S2, configuration.GetConnectionString("Bankingdb"));

			// Act
			using var connection = sut.GetConnection();

			// Assert
			AssertClosedConnection(connection, S1);
		}

		// UT-SV-CONNFACT-004
		[Fact]
		public void Constructor_MissingBankingdb_ThrowsArgumentException()
		{
			// Arrange
			var configuration = CreateConfiguration(null);
			using var cleanup = configuration as IDisposable;
			Assert.Null(configuration.GetConnectionString("Bankingdb"));

			// Act
			var exception = Assert.Throws<ArgumentException>(() =>
			{
				_ = new ConnectionFactory(configuration);
			});

			// Assert
			Assert.Equal("Connection string 'Bankingdb' is required.", exception.Message);
		}

		// UT-SV-CONNFACT-005
		[Fact]
		public void Constructor_EmptyConnectionString_DoesNotRejectAtConstruction()
		{
			// Arrange
			var configuration = CreateConfiguration(string.Empty);
			using var cleanup = configuration as IDisposable;
			Assert.Equal(string.Empty, configuration.GetConnectionString("Bankingdb"));

			// Act
			ConnectionFactory? sut = null;
			var exception = Record.Exception(() =>
			{
				sut = new ConnectionFactory(configuration);
			});

			// Assert
			Assert.Null(exception);
			Assert.NotNull(sut);
		}

		// UT-SV-CONNFACT-006
		[Fact]
		public void Constructor_WhitespaceConnectionString_DoesNotRejectAtConstruction()
		{
			// Arrange
			const string whitespace = "   ";
			var configuration = CreateConfiguration(whitespace);
			using var cleanup = configuration as IDisposable;
			Assert.Equal(whitespace, configuration.GetConnectionString("Bankingdb"));

			// Act
			ConnectionFactory? sut = null;
			var exception = Record.Exception(() =>
			{
				sut = new ConnectionFactory(configuration);
			});

			// Assert
			Assert.Null(exception);
			Assert.NotNull(sut);
		}

		// UT-SV-CONNFACT-007
		[Fact]
		public void GetConnection_MalformedConnectionString_PropagatesArgumentException()
		{
			// Arrange
			var configuration = CreateConfiguration("not-a-connection-string");
			using var cleanup = configuration as IDisposable;
			var sut = new ConnectionFactory(configuration);

			// Act / Assert
			IDbConnection? connection = null;
			try
			{
				Assert.ThrowsAny<ArgumentException>(() =>
				{
					connection = sut.GetConnection();
				});
			}
			finally
			{
				// 予期せず生成できた場合も破棄する。破棄時の例外は期待例外と区別する。
				connection?.Dispose();
			}
		}

		private static IConfigurationRoot CreateConfiguration(string? bankingConnectionString)
		{
			var values = new Dictionary<string, string?>
			{
				[OtherKey] = S2
			};

			if (bankingConnectionString is not null)
				values[BankingKey] = bankingConnectionString;

			return new ConfigurationBuilder()
				.AddInMemoryCollection(values)
				.Build();
		}

		private static void AssertClosedConnection(IDbConnection connection, string expected)
		{
			var npgsql = Assert.IsType<NpgsqlConnection>(connection);
			Assert.Equal(ConnectionState.Closed, npgsql.State);

			var actualSettings = new NpgsqlConnectionStringBuilder(npgsql.ConnectionString);
			var expectedSettings = new NpgsqlConnectionStringBuilder(expected);

			Assert.Equal(expectedSettings.Host, actualSettings.Host);
			Assert.Equal(expectedSettings.Port, actualSettings.Port);
			Assert.Equal(expectedSettings.Database, actualSettings.Database);
			Assert.Equal(expectedSettings.Username, actualSettings.Username);
		}
	}
}