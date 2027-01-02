using System.Text;
using Moq;
using ServerProject.Common;

namespace ServerProject.Tests.Common.Infrastructure.Repositories
{
	public class RepositoryBaseTests
	{
		// UT-SV-REPOBASE-001
		[Fact]
		public void Constructor_DataAccessProvided_StoresSameInstance()
		{
			// Arrange
			var mock = CreateDataAccessMock();

			// Act
			var sut = new TestRepository(mock.Object);

			// Assert
			Assert.Same(mock.Object, sut.CurrentDataAccess);
			mock.VerifyNoOtherCalls();
		}

		// UT-SV-REPOBASE-002
		[Fact]
		public void DataAccess_NewInstanceAssigned_ReplacesPreviousInstance()
		{
			// Arrange
			var mockA = CreateDataAccessMock();
			var mockB = CreateDataAccessMock();
			var sut = new TestRepository(mockA.Object);
			Assert.Same(mockA.Object, sut.CurrentDataAccess);

			// Act
			sut.DataAccess = mockB.Object;

			// Assert
			Assert.Same(mockB.Object, sut.CurrentDataAccess);
			Assert.NotSame(mockA.Object, sut.CurrentDataAccess);
			mockA.VerifyNoOtherCalls();
			mockB.VerifyNoOtherCalls();
		}

		// UT-SV-REPOBASE-003
		[Fact]
		public void LoadSql_ExistingUtf8File_ReturnsExactContent()
		{
			// Arrange
			var mock = CreateDataAccessMock();
			var sut = new TestRepository(mock.Object);
			using var files = new SqlTestDirectory();
			const string expected = "-- 日本語・中文\r\nSELECT 1;\r\n";
			var key = files.GetKey("Query");
			files.WriteSql("Query", expected);

			// Act
			var actual = sut.LoadSqlForTest(key);

			// Assert
			Assert.Equal(expected, actual);
			mock.VerifyNoOtherCalls();
		}

		// UT-SV-REPOBASE-004
		[Fact]
		public void LoadSql_EmptyFile_ReturnsEmptyString()
		{
			// Arrange
			var mock = CreateDataAccessMock();
			var sut = new TestRepository(mock.Object);
			using var files = new SqlTestDirectory();
			var key = files.GetKey("Empty");
			var path = files.GetPath("Empty");
			File.WriteAllBytes(path, Array.Empty<byte>());
			Assert.Equal(0L, new FileInfo(path).Length);

			// Act
			var actual = sut.LoadSqlForTest(key);

			// Assert
			Assert.Equal(string.Empty, actual);
			mock.VerifyNoOtherCalls();
		}

		// UT-SV-REPOBASE-005
		[Fact]
		public void LoadSql_KeyWithMultipleDots_ResolvesRemainingDotsAsFileName()
		{
			// Arrange
			var mock = CreateDataAccessMock();
			var sut = new TestRepository(mock.Object);
			using var files = new SqlTestDirectory();
			const string expected = "SELECT 2;";
			var key = files.GetKey("Query.V2");
			files.WriteSql("Query.V2", expected);

			// Act
			var actual = sut.LoadSqlForTest(key);

			// Assert
			Assert.Equal(expected, actual);
			mock.VerifyNoOtherCalls();
		}

		// UT-SV-REPOBASE-006
		[Fact]
		public void LoadSql_KeyWithoutDot_ThrowsArgumentException()
		{
			// Arrange
			var mock = CreateDataAccessMock();
			var sut = new TestRepository(mock.Object);
			var key = SqlTestDirectory.CreateUniqueFolderName();

			// Act
			var actual = Assert.Throws<ArgumentException>(() =>
			{
				_ = sut.LoadSqlForTest(key);
			});

			// Assert
			Assert.Equal($"Invalid SQL key format: {key}", actual.Message);
			mock.VerifyNoOtherCalls();
		}

		// UT-SV-REPOBASE-007
		[Fact]
		public void LoadSql_EmptyKey_ThrowsArgumentException()
		{
			// Arrange
			var mock = CreateDataAccessMock();
			var sut = new TestRepository(mock.Object);
			var key = string.Empty;

			// Act
			var actual = Assert.Throws<ArgumentException>(() =>
			{
				_ = sut.LoadSqlForTest(key);
			});

			// Assert
			Assert.Equal("Invalid SQL key format: ", actual.Message);
			mock.VerifyNoOtherCalls();
		}

		// UT-SV-REPOBASE-008
		[Fact]
		public void LoadSql_NullKey_ThrowsArgumentNullException()
		{
			// Arrange
			var mock = CreateDataAccessMock();
			var sut = new TestRepository(mock.Object);

			// Act
			var actual = Assert.Throws<ArgumentNullException>(() =>
			{
				_ = sut.LoadSqlForTest(null!);
			});

			// Assert
			Assert.Equal("key", actual.ParamName);
			mock.VerifyNoOtherCalls();
		}

		// UT-SV-REPOBASE-009
		[Fact]
		public void LoadSql_MissingSqlFile_ThrowsFileNotFoundException()
		{
			// Arrange
			var mock = CreateDataAccessMock();
			var sut = new TestRepository(mock.Object);
			using var files = new SqlTestDirectory();
			var key = files.GetKey("Missing");
			var path = files.GetPath("Missing");
			Assert.False(File.Exists(path));

			// Act
			var actual = Assert.Throws<FileNotFoundException>(() =>
			{
				_ = sut.LoadSqlForTest(key);
			});

			// Assert
			Assert.Equal($"SQL file not found: {path}", actual.Message);
			mock.VerifyNoOtherCalls();
		}

		// UT-SV-REPOBASE-010
		[Fact]
		public void LoadSql_FileCreatedAfterFailedLoad_ReturnsNewContent()
		{
			// Arrange
			var mock = CreateDataAccessMock();
			var sut = new TestRepository(mock.Object);
			using var files = new SqlTestDirectory();
			const string expected = "SELECT 3;";
			var key = files.GetKey("Retry");
			var path = files.GetPath("Retry");
			Assert.False(File.Exists(path));

			// Act & Assert: 初回読み込みは失敗し、キャッシュに登録されない。
			var exception = Assert.Throws<FileNotFoundException>(() =>
			{
				_ = sut.LoadSqlForTest(key);
			});
			Assert.Equal($"SQL file not found: {path}", exception.Message);

			// Act: 同一キーのファイルを作成して再読み込みする。
			files.WriteSql("Retry", expected);
			var actual = sut.LoadSqlForTest(key);

			// Assert
			Assert.Equal(expected, actual);
			mock.VerifyNoOtherCalls();
		}

		// UT-SV-REPOBASE-011
		[Fact]
		public void LoadSql_FileChangedAfterFirstLoad_ReturnsCachedContent()
		{
			// Arrange
			var mock = CreateDataAccessMock();
			var sut = new TestRepository(mock.Object);
			using var files = new SqlTestDirectory();
			const string original = "SELECT 10;";
			const string updated = "SELECT 20;";
			var key = files.GetKey("Cache");
			var path = files.GetPath("Cache");
			files.WriteSql("Cache", original);

			// Act
			var actual1 = sut.LoadSqlForTest(key);
			files.WriteSql("Cache", updated);
			Assert.Equal(updated, File.ReadAllText(path, Encoding.UTF8));
			var actual2 = sut.LoadSqlForTest(key);

			// Assert
			Assert.Equal(original, actual1);
			Assert.Equal(original, actual2);
			Assert.NotEqual(updated, actual2);
			mock.VerifyNoOtherCalls();
		}

		// UT-SV-REPOBASE-012
		[Fact]
		public void LoadSql_FileDeletedAfterFirstLoad_OtherInstanceReturnsCachedContent()
		{
			// Arrange
			var mockA = CreateDataAccessMock();
			var mockB = CreateDataAccessMock();
			var sutA = new TestRepository(mockA.Object);
			var sutB = new TestRepository(mockB.Object);
			using var files = new SqlTestDirectory();
			const string expected = "SELECT 30;";
			var key = files.GetKey("Shared");
			var path = files.GetPath("Shared");
			files.WriteSql("Shared", expected);

			// Act
			var actual1 = sutA.LoadSqlForTest(key);
			File.Delete(path);
			Assert.False(File.Exists(path));
			var actual2 = sutB.LoadSqlForTest(key);

			// Assert
			Assert.Same(mockA.Object, sutA.CurrentDataAccess);
			Assert.Same(mockB.Object, sutB.CurrentDataAccess);
			Assert.NotSame(sutA, sutB);
			Assert.Equal(expected, actual1);
			Assert.Equal(expected, actual2);
			mockA.VerifyNoOtherCalls();
			mockB.VerifyNoOtherCalls();
		}

		// UT-SV-REPOBASE-013
		[Fact]
		public void LoadSql_DifferentKeys_ReturnsEachCachedContent()
		{
			// Arrange
			var mock = CreateDataAccessMock();
			var sut = new TestRepository(mock.Object);
			using var files1 = new SqlTestDirectory();
			using var files2 = new SqlTestDirectory(files1.FolderName + "_Other");
			const string expected1 = "SELECT 41;";
			const string expected2 = "SELECT 42;";
			const string expected3 = "SELECT 43;";
			var key1 = files1.GetKey("Query");
			var key2 = files1.GetKey("Other");
			var key3 = files2.GetKey("Query");
			files1.WriteSql("Query", expected1);
			files1.WriteSql("Other", expected2);
			files2.WriteSql("Query", expected3);

			// Act: 初回はファイルから取得する。
			var actual1 = sut.LoadSqlForTest(key1);
			var actual2 = sut.LoadSqlForTest(key2);
			var actual3 = sut.LoadSqlForTest(key3);

			// Assert: フォルダ名とファイル名を含むキーの独立性を確認する。
			Assert.Equal(expected1, actual1);
			Assert.Equal(expected2, actual2);
			Assert.Equal(expected3, actual3);

			// Act: 元ファイルを削除し、別の順序でキャッシュから取得する。
			var path1 = files1.GetPath("Query");
			var path2 = files1.GetPath("Other");
			var path3 = files2.GetPath("Query");
			File.Delete(path1);
			File.Delete(path2);
			File.Delete(path3);
			Assert.False(File.Exists(path1));
			Assert.False(File.Exists(path2));
			Assert.False(File.Exists(path3));

			var cached3 = sut.LoadSqlForTest(key3);
			var cached1 = sut.LoadSqlForTest(key1);
			var cached2 = sut.LoadSqlForTest(key2);

			// Assert
			Assert.Equal(expected3, cached3);
			Assert.Equal(expected1, cached1);
			Assert.Equal(expected2, cached2);
			mock.VerifyNoOtherCalls();
		}

		// UT-SV-REPOBASE-014
		[Fact]
		public async Task LoadSql_ConcurrentCalls_ReturnSameContent()
		{
			// Arrange
			const int taskCount = 8;
			const string expected = "SELECT 50;";
			using var files = new SqlTestDirectory();
			var key = files.GetKey("Concurrent");
			files.WriteSql("Concurrent", expected);

			var mocks = Enumerable.Range(0, taskCount)
				.Select(_ => CreateDataAccessMock())
				.ToArray();
			var repositories = mocks
				.Select(mock => new TestRepository(mock.Object))
				.ToArray();

			var allReady = new TaskCompletionSource<bool>(
				TaskCreationOptions.RunContinuationsAsynchronously);
			var startGate = new TaskCompletionSource<bool>(
				TaskCreationOptions.RunContinuationsAsynchronously);
			var readyCount = 0;

			// Act: 各タスクを開始ゲートまで進めてから並行呼出しを行う。
			var tasks = repositories.Select(sut => Task.Run(async () =>
			{
				if (Interlocked.Increment(ref readyCount) == taskCount)
				{
					allReady.SetResult(true);
				}

				await startGate.Task;
				return sut.LoadSqlForTest(key);
			})).ToArray();

			await allReady.Task;
			startGate.SetResult(true);
			var results = await Task.WhenAll(tasks);

			// Assert: Value Factory の実行回数や厳密な同時開始は保証しない。
			Assert.Equal(taskCount, results.Length);
			Assert.All(results, actual => Assert.Equal(expected, actual));
			foreach (var mock in mocks)
			{
				mock.VerifyNoOtherCalls();
			}
		}

		// UT-SV-REPOBASE-015
		[Fact]
		public void TryWriteLog_ActionSucceeds_InvokesOnceWithoutException()
		{
			// Arrange
			var mock = CreateDataAccessMock();
			var sut = new TestRepository(mock.Object);

			var callCount = 0;
			Action writeLog = () => callCount++;

			// Act
			var actual = Record.Exception(() =>
				sut.TryWriteLogForTest(writeLog));

			// Assert
			Assert.Equal(1, callCount);
			Assert.Null(actual);

			mock.VerifyNoOtherCalls();
		}

		// UT-SV-REPOBASE-016
		[Fact]
		public void TryWriteLog_ActionThrows_SuppressesExceptionWithoutRetry()
		{
			// Arrange
			var mock = CreateDataAccessMock();
			var sut = new TestRepository(mock.Object);

			var callCount = 0;
			var expectedException = new InvalidOperationException(
				"Simulated log failure.");

			Action writeLog = () =>
			{
				callCount++;
				throw expectedException;
			};

			// Act
			var actual = Record.Exception(() =>
				sut.TryWriteLogForTest(writeLog));

			// Assert
			Assert.Equal(1, callCount);
			Assert.Null(actual);

			mock.VerifyNoOtherCalls();
		}

		private static Mock<IDataAccess> CreateDataAccessMock()
		{
			return new Mock<IDataAccess>(MockBehavior.Strict);
		}

		// 製品コードの変更やリフレクションを行わず、protected メンバーを検証する。
		private sealed class TestRepository : RepositoryBase
		{
			public TestRepository(IDataAccess dataAccess) : base(dataAccess)
			{
			}

			public IDataAccess CurrentDataAccess => _dataAccess;

			public string LoadSqlForTest(string key)
			{
				return LoadSql(key);
			}

			public void TryWriteLogForTest(Action writeLog)
			{
				TryWriteLog(writeLog);
			}
		}

		// テストケース専用ディレクトリ。static キャッシュには直接アクセスしない。
		private sealed class SqlTestDirectory : IDisposable
		{
			private static readonly UTF8Encoding Utf8WithoutBom = new(false);
			private readonly string _directoryPath;

			public SqlTestDirectory() : this(CreateUniqueFolderName())
			{
			}

			public SqlTestDirectory(string folderName)
			{
				FolderName = folderName;
				_directoryPath = Path.Combine(AppContext.BaseDirectory, "Sql", FolderName);

				// 既存ディレクトリ・ファイルをテスト用として使用しない。
				if (Directory.Exists(_directoryPath) || File.Exists(_directoryPath))
				{
					throw new IOException($"Test SQL directory already exists: {_directoryPath}");
				}

				Directory.CreateDirectory(_directoryPath);
			}

			public string FolderName { get; }

			public static string CreateUniqueFolderName()
			{
				return $"UT_RepositoryBase_{Guid.NewGuid():N}";
			}

			public string GetKey(string fileName)
			{
				return $"{FolderName}.{fileName}";
			}

			public string GetPath(string fileName)
			{
				return Path.Combine(_directoryPath, fileName + ".sql");
			}

			public void WriteSql(string fileName, string content)
			{
				File.WriteAllText(GetPath(fileName), content, Utf8WithoutBom);
			}

			public void Dispose()
			{
				// using により例外時も後片付けする。親の Sql ディレクトリは削除しない。
				Directory.Delete(_directoryPath, recursive: true);
			}
		}
	}
}