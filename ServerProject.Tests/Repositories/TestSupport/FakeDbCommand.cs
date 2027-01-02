using System.Data;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;

namespace ServerProject.Tests.Repositories.TestSupport
{
	internal sealed class FakeDbCommand : DbCommand
	{
		private readonly FakeDbConnection _owner;
		private readonly FakeDbParameterCollection _parameters = new();

		private DbConnection? _connection;
		private DbTransaction? _transaction;

		public FakeDbCommand(FakeDbConnection connection)
		{
			_owner = connection;
			_connection = connection;
		}

		[AllowNull]
		public override string CommandText { get; set; } = string.Empty;

		public override int CommandTimeout { get; set; } = 30;

		public override CommandType CommandType { get; set; }
			= CommandType.Text;

		public override bool DesignTimeVisible { get; set; }

		public override UpdateRowSource UpdatedRowSource { get; set; }

		protected override DbConnection? DbConnection
		{
			get => _connection;
			set => _connection = value;
		}

		protected override DbTransaction? DbTransaction
		{
			get => _transaction;
			set => _transaction = value;
		}

		protected override DbParameterCollection DbParameterCollection
			=> _parameters;

		protected override DbParameter CreateDbParameter()
		{
			return new FakeDbParameter();
		}

		public override int ExecuteNonQuery()
		{
			return (int)Execute(FakeDbOperation.NonQuery)!;
		}

		public override object? ExecuteScalar()
		{
			return Execute(FakeDbOperation.Scalar);
		}

		protected override DbDataReader ExecuteDbDataReader(
			CommandBehavior behavior)
		{
			return (DbDataReader)Execute(FakeDbOperation.Reader)!;
		}

		public override Task<int> ExecuteNonQueryAsync(
			CancellationToken cancellationToken)
		{
			return RunAsync(ExecuteNonQuery, cancellationToken);
		}

		public override Task<object?> ExecuteScalarAsync(
			CancellationToken cancellationToken)
		{
			return RunAsync(ExecuteScalar, cancellationToken);
		}

		protected override Task<DbDataReader> ExecuteDbDataReaderAsync(
			CommandBehavior behavior,
			CancellationToken cancellationToken)
		{
			return RunAsync(
				() => ExecuteDbDataReader(behavior),
				cancellationToken);
		}

		public override void Cancel()
		{
			// 实际数据库命令取消不属于本 Fake 的模拟范围。
		}

		public override void Prepare()
		{
			// 实际数据库命令预编译不属于本 Fake 的模拟范围。
		}

		private object? Execute(FakeDbOperation operation)
		{
			if (!ReferenceEquals(_connection, _owner))
			{
				throw new InvalidOperationException(
					"The command connection does not match its owner.");
			}

			return _owner.Execute(this, operation);
		}

		/// <summary>
		/// 将模拟数据库执行结果或异常转换为 Task。
		/// </summary>
		private static Task<T> RunAsync<T>(
			Func<T> action,
			CancellationToken cancellationToken)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return Task.FromCanceled<T>(cancellationToken);
			}

			try
			{
				return Task.FromResult(action());
			}
			catch (Exception ex)
			{
				return Task.FromException<T>(ex);
			}
		}
	}
}