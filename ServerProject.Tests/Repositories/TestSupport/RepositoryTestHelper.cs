using System.Data.Common;
using System.Text;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using ServerProject.Common;

namespace ServerProject.Tests.Repositories.TestSupport
{
	internal static class RepositoryTestHelper
	{
		/// <summary>
		/// 生成数据访问接口的 Mock。
		/// </summary>
		public static Mock<IDataAccess> CreateDataAccessMock(
			FakeDbConnection connection,
			DbTransaction? transaction = null)
		{
			var mock = new Mock<IDataAccess>(MockBehavior.Strict);

			mock.SetupGet(x => x.DbConnection)
				.Returns(connection);

			mock.SetupGet(x => x.DbTransaction)
				.Returns(transaction);

			mock.SetupGet(x => x.UseTransaction)
				.Returns(transaction != null);

			return mock;
		}

		/// <summary>
		/// 生成数据库事务对象的 Mock。
		/// </summary>
		public static Mock<DbTransaction> CreateTransactionMock(
			FakeDbConnection connection)
		{
			var mock = new Mock<DbTransaction>(MockBehavior.Strict);

			mock.Protected()
				.SetupGet<DbConnection>("DbConnection")
				.Returns(connection);

			return mock;
		}

		/// <summary>
		/// 生成日志接口的 Mock。
		/// </summary>
		public static Mock<ILogger<T>> CreateLoggerMock<T>()
		{
			return new Mock<ILogger<T>>(MockBehavior.Loose);
		}

		/// <summary>
		/// 从测试输出目录读取产品 SQL 文件。
		/// </summary>
		public static string ReadSql(
			string folder,
			string fileName)
		{
			var path = Path.Combine(
				AppContext.BaseDirectory,
				"Sql",
				folder,
				fileName + ".sql");

			return File.ReadAllText(path, Encoding.UTF8);
		}
	}
}