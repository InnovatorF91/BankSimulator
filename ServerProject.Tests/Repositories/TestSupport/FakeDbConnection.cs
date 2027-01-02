using System.Data;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;

namespace ServerProject.Tests.Repositories.TestSupport
{
	internal enum FakeDbOperation
	{
		Reader,
		Scalar,
		NonQuery
	}

	internal sealed record FakeDbParameterSnapshot(string Name,object? Value,DbType DbType);

	internal sealed record FakeDbExecution(
		FakeDbOperation Operation,
		string CommandText,
		CommandType CommandType,
		DbTransaction? Transaction,
		IReadOnlyList<FakeDbParameterSnapshot> Parameters);

	internal sealed class FakeDbConnection : DbConnection
	{
		private sealed record PlannedExecution(
			FakeDbOperation Operation,
			Func<object?> GetResult);

		private readonly Queue<PlannedExecution> _planned = new();
		private readonly List<FakeDbExecution> _executions = new();

		private ConnectionState _state = ConnectionState.Open;

		[AllowNull]
		public override string ConnectionString { get; set; }
			= "RepositoryUnitTest";

		public override string Database => "RepositoryUnitTest";

		public override string DataSource => "FakeDataSource";

		public override string ServerVersion => "1.0";

		public override ConnectionState State => _state;

		/// <summary>
		/// 数据库命令执行履历。
		/// </summary>
		public IReadOnlyList<FakeDbExecution> Executions => _executions;

		/// <summary>
		/// 尚未执行的预设命令件数。
		/// </summary>
		public int PendingCount => _planned.Count;

		public int OpenCount { get; private set; }

		public int CloseCount { get; private set; }

		/// <summary>
		/// 预设查询结果。
		/// </summary>
		public void EnqueueReader(DataTable table)
		{
			ArgumentNullException.ThrowIfNull(table);

			_planned.Enqueue(new PlannedExecution(
				FakeDbOperation.Reader,
				() => table.CreateDataReader()));
		}

		/// <summary>
		/// 预设标量结果。
		/// </summary>
		public void EnqueueScalar(object? value)
		{
			_planned.Enqueue(new PlannedExecution(
				FakeDbOperation.Scalar,
				() => value));
		}

		/// <summary>
		/// 预设受影响行数。
		/// </summary>
		public void EnqueueNonQuery(int affectedRows)
		{
			_planned.Enqueue(new PlannedExecution(
				FakeDbOperation.NonQuery,
				() => affectedRows));
		}

		/// <summary>
		/// 预设指定类型的数据库执行异常。
		/// </summary>
		public void EnqueueException(
			FakeDbOperation operation,
			Exception exception)
		{
			ArgumentNullException.ThrowIfNull(exception);

			_planned.Enqueue(new PlannedExecution(
				operation,
				() => throw exception));
		}

		/// <summary>
		/// 记录命令信息并取得预设执行结果。
		/// </summary>
		internal object? Execute(
			FakeDbCommand command,
			FakeDbOperation operation)
		{
			if (_state != ConnectionState.Open)
			{
				throw new InvalidOperationException(
					"The fake connection is not open.");
			}

			var parameters = command.Parameters
				.Cast<DbParameter>()
				.Select(parameter => new FakeDbParameterSnapshot(
					parameter.ParameterName,
	                parameter.Value,
	                parameter.DbType))
				.ToArray();

			_executions.Add(new FakeDbExecution(
				operation,
				command.CommandText,
				command.CommandType,
				command.Transaction,
				parameters));

			if (_planned.Count == 0)
			{
				throw new InvalidOperationException(
					"No fake database execution has been configured.");
			}

			var planned = _planned.Peek();

			if (planned.Operation != operation)
			{
				throw new InvalidOperationException(
					$"Expected operation {planned.Operation}, " +
					$"but received {operation}.");
			}

			_planned.Dequeue();

			return planned.GetResult();
		}

		public override void Open()
		{
			OpenCount++;
			_state = ConnectionState.Open;
		}

		public override void Close()
		{
			CloseCount++;
			_state = ConnectionState.Closed;
		}

		public override void ChangeDatabase(string databaseName)
		{
			throw new NotSupportedException();
		}

		protected override DbTransaction BeginDbTransaction(
			IsolationLevel isolationLevel)
		{
			throw new NotSupportedException(
				"Use a mocked DbTransaction for Repository tests.");
		}

		protected override DbCommand CreateDbCommand()
		{
			return new FakeDbCommand(this);
		}
	}
}