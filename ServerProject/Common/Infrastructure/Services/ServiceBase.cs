using Npgsql;
using ShareProject.Common;
using System.Data.Common;

namespace ServerProject.Common
{
	/// <summary>
	/// 邏輯基類：統一管理 DB 連線/交易/例外翻譯
	/// </summary>
	public class ServiceBase
	{
		protected readonly IConnectionFactory _connectionFactory;
		private readonly ILogger _rollbackLogger;

		public ServiceBase(IConnectionFactory connectionFactory, ILogger rollbackLogger)
		{
			_connectionFactory = connectionFactory
				?? throw new ArgumentNullException(nameof(connectionFactory));
			_rollbackLogger = rollbackLogger
				?? throw new ArgumentNullException(nameof(rollbackLogger));
		}

		protected virtual Task<IDataAccess> CreateConnectionAsync(bool transaction = false)
		{
			var conn = _connectionFactory.GetConnection();

			IDataAccess da = new DataAccess(
				conn,
				_rollbackLogger,
				useTransaction: transaction);

			return Task.FromResult(da);
		}

		/// <summary>
		/// 不使用交易：統一翻譯 DB 例外為 UnableToOperateDBException
		/// </summary>
		protected async Task<T> ExecuteDbAsync<T>(
			Func<IDataAccess, Task<T>> action,
			string operationName = "DB operation")
		{
			IDataAccess? da = null; // 初始化為 null，避免編譯器警告
			try
			{
				da = await CreateConnectionAsync(transaction: false);

				return await action(da);
			}
			catch (DbException ex)
			{
				throw new UnableToOperateDBException($"{operationName} failed.", ex);
			}
			catch (TimeoutException ex)
			{
				throw new UnableToOperateDBException($"{operationName} timed out.", ex);
			}
			finally
			{
				TryDispose(da, operationName);
			}
		}

		/// <summary>
		/// 使用交易：自動 Commit/Rollback，並統一翻譯 DB 例外
		/// </summary>
		protected async Task<T> ExecuteInTxAsync<T>(
			Func<IDataAccess, Task<T>> action,
			string operationName = "DB transaction")
		{
			IDataAccess? da = null;

			try
			{
				da = await CreateConnectionAsync(transaction: true);

				var result = await action(da);

				da.Commit();

				return result;
			}
			catch (PostgresException ex)
				when (ex.SqlState == PostgresErrorCodes.DeadlockDetected)
			{
				if (da != null)
					TryRollback(da, operationName);

				throw new DbDeadlockException(
					$"{operationName} failed due to a database deadlock.",
					ex);
			}
			catch (PostgresException ex)
				when (ex.SqlState == PostgresErrorCodes.UniqueViolation && ex.ConstraintName == "uk_card_number")
			{
				if (da != null)
				{
					TryRollback(da, operationName);
				}

				throw new CardNumberConflictException(
					"The generated card number already exists.",
					ex);
			}
			catch (PostgresException ex)
				when (ex.SqlState == PostgresErrorCodes.UniqueViolation
				&& ex.TableName == "Customers"
				&& (ex.ConstraintName is "uk_email" or "uk_phone"))
			{
				if (da != null)
				{
					TryRollback(da, operationName);
				}

				throw new CustomerOperationException(
					CustomerErrorCode.DuplicateCustomer,
					"The phone number or email address is already registered.",
					ex);
			}
			catch (DbException ex)
			{
				if (da != null)
					TryRollback(da, operationName);

				throw new UnableToOperateDBException(
					$"{operationName} failed.", ex);
			}
			catch (TimeoutException ex)
			{
				if (da != null)
					TryRollback(da, operationName);

				throw new UnableToOperateDBException(
					$"{operationName} timed out.", ex);
			}
			catch
			{
				if (da != null)
					TryRollback(da, operationName);

				throw;
			}
			finally
			{
				TryDispose(da, operationName);
			}
		}

		/// <summary>
		/// void 版本：不使用交易
		/// </summary>
		protected Task ExecuteDbAsync(
			Func<IDataAccess, Task> action,
			string operationName = "DB operation")
			=> ExecuteDbAsync(async da => { await action(da); return true; }, operationName);

		/// <summary>
		/// void 版本：使用交易
		/// </summary>
		protected Task ExecuteInTxAsync(
			Func<IDataAccess, Task> action,
			string operationName = "DB transaction")
			=> ExecuteInTxAsync(async da => { await action(da); return true; }, operationName);

		/// <summary>
		/// 嘗試回滾交易，避免覆蓋原始例外
		/// </summary>
		/// <param name="da">IDataAccess 實例</param>
		/// <param name="operationName">正在执行的数据库事务操作名称。</param>
		private void TryRollback(IDataAccess da, string operationName)
		{
			try
			{
				da.Rollback();
			}
			catch (Exception ex)
			{
				try
				{
					_rollbackLogger.LogError(
						ex,
						"Database transaction rollback failed. Operation={Operation}",
						operationName);
				}
				catch (Exception)
				{
					// 日志异常不得覆盖原始异常。
				}
			}
		}

		/// <summary>
		/// 尝试释放数据访问资源，保留原始处理结果或异常。
		/// </summary>
		private void TryDispose(IDataAccess? da, string operationName)
		{
			try
			{
				da?.Dispose();
			}
			catch (Exception ex)
			{
				try
				{
					_rollbackLogger.LogError(
						ex,
						"Database access disposal failed. Operation={Operation}",
						operationName);
				}
				catch (Exception)
				{
					// 日志异常不得覆盖原始处理结果或异常。
				}
			}
		}
	}
}