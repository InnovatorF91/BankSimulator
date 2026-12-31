using System.Data;
using System.Diagnostics.CodeAnalysis;

namespace ServerProject.Common
{
	public class DataAccess : IDataAccess
	{
		/// <summary>
		/// 數據庫連接對象
		/// </summary>
		private readonly IDbConnection _conn;

		/// <summary>
		/// 资源释放异常日志记录器
		/// </summary>
		private readonly ILogger _logger;

		/// <summary>
		/// 數據庫交易對象
		/// </summary>
		private IDbTransaction? _tx;

		/// <summary>
		/// 是否已經釋放資源
		/// </summary>
		private bool _disposed;

		/// <summary>
		/// 是否使用交易
		/// </summary>
		[ExcludeFromCodeCoverage]
		public bool UseTransaction { get; }

		/// <summary>
		/// 數據庫連接對象
		/// </summary>
		public IDbConnection DbConnection => _conn;

		/// <summary>
		/// 數據庫交易對象
		/// </summary>
		public IDbTransaction? DbTransaction => _tx;

		/// <summary>
		/// 初始化 DataAccess 類別的新實例
		/// </summary>
		/// <param name="connection">数据库连接对象</param>
		/// <param name="logger">日志记录器</param>
		/// <param name="useTransaction">是否使用交易</param>
		/// <param name="isolationLevel">交易隔離級別</param>
		/// <exception cref="ArgumentNullException"></exception>
		public DataAccess(
			IDbConnection connection,
			ILogger logger,
			bool useTransaction = false,
			IsolationLevel isolationLevel = IsolationLevel.ReadCommitted)
		{
			_conn = connection
				?? throw new ArgumentNullException(nameof(connection));
			_logger = logger
				?? throw new ArgumentNullException(nameof(logger));

			try
			{
				_conn.Open();

				if (useTransaction)
				{
					_tx = _conn.BeginTransaction(isolationLevel);
				}

				UseTransaction = useTransaction;
			}
			catch
			{
				try
				{
					_conn.Dispose();
				}
				catch (Exception ex)
				{
					// 仅记录清理异常，不覆盖 Open / BeginTransaction 的原始异常。
					LogCleanupFailure(ex, "Constructor", "Connection");
				}

				throw;
			}
		}

		/// <summary>
		/// 提交交易
		/// </summary>
		/// <exception cref="InvalidOperationException">没有活动的交易可提交 </exception>
		public void Commit()
		{
			ThrowIfDisposed();

			if (_tx == null)
				throw new InvalidOperationException(
					"No active transaction to commit.");

			var tx = _tx;

			try
			{
				tx.Commit();
			}
			finally
			{
				_tx = null;

				try
				{
					tx.Dispose();
				}
				catch (Exception ex)
				{
					// 不让资源释放异常覆盖 Commit 的结果。
					LogCleanupFailure(ex, nameof(Commit), "Transaction");
				}
			}
		}

		/// <summary>
		/// 回滚交易
		/// </summary>
		public void Rollback()
		{
			ThrowIfDisposed();

			if (_tx == null)
				return;

			var tx = _tx;

			try
			{
				tx.Rollback();
			}
			finally
			{
				_tx = null;

				try
				{
					tx.Dispose();
				}
				catch (Exception ex)
				{
					// 不让 Dispose 异常覆盖 Rollback 的结果。
					LogCleanupFailure(ex, nameof(Rollback), "Transaction");
				}
			}
		}

		/// <summary>
		/// 釋放資源。清理异常仅记录日志，不覆盖业务处理结果。
		/// </summary>
		public void Dispose()
		{
			if (_disposed)
				return;

			// 先终止对象的使用并清除事务引用，避免释放异常造成状态不一致。
			// _disposed 表示本对象不再可用，不代表底层资源必然释放成功。
			_disposed = true;
			var tx = _tx;
			_tx = null;

			try
			{
				tx?.Dispose();
			}
			catch (Exception ex)
			{
				LogCleanupFailure(ex, nameof(Dispose), "Transaction");
			}
			finally
			{
				// 即使事务释放失败，也必须尝试释放数据库连接。
				try
				{
					_conn.Dispose();
				}
				catch (Exception ex)
				{
					LogCleanupFailure(ex, nameof(Dispose), "Connection");
				}
				finally
				{
					GC.SuppressFinalize(this);
				}
			}
		}

		/// <summary>
		/// 记录资源释放异常，避免日志组件自身的异常覆盖原始处理结果。
		/// </summary>
		private void LogCleanupFailure(Exception exception, string operation, string resource)
		{
			try
			{
				_logger.LogError(
					exception,
					"Database resource cleanup failed. Component={Component} Operation={Operation} Resource={Resource}",
					nameof(DataAccess),
					operation,
					resource);
			}
			catch (Exception)
			{
				// 在清理失败路径上，日志尽力写入；日志提供器故障不得覆盖原始处理结果。
			}
		}

		/// <summary>
		/// 檢查是否已經釋放資源，如果已經釋放則拋出 ObjectDisposedException
		/// </summary>
		private void ThrowIfDisposed()
		{
			if (_disposed)
				throw new ObjectDisposedException(nameof(DataAccess));
		}
	}
}