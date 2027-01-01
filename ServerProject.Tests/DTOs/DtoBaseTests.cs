using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class DtoBaseTests
	{
		// UT-SV-DTOBASE-001
		[Fact]
		public void Constructor_NewInstance_HasDefaultState()
		{
			// Act
			var dto = new TestDto();

			// Assert
			Assert.False(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
		}

		// UT-SV-DTOBASE-002
		[Fact]
		public void MarkSuccess_DefaultArguments_SetsSuccessState()
		{
			// Arrange
			var dto = new TestDto();

			// Act
			dto.SetSuccess();

			// Assert
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
		}

		// UT-SV-DTOBASE-003
		[Fact]
		public void MarkSuccess_ExplicitMessage_SetsSuccessState()
		{
			// Arrange
			var dto = new TestDto();

			// Act
			dto.SetSuccess(0, "Accepted.");

			// Assert
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Equal("Accepted.", dto.Message);
		}

		// UT-SV-DTOBASE-004
		[Fact]
		public void MarkFail_ValidError_SetsFailureState()
		{
			// Arrange
			var dto = new TestDto();

			// Act
			dto.SetFailure((int)AuthErrorCode.LogoutUserNotFound, "User not found.");

			// Assert
			Assert.False(dto.Success);
			Assert.Equal(1201, dto.Code);
			Assert.Equal("User not found.", dto.Message);
		}

		// UT-SV-DTOBASE-005
		[Fact]
		public void MarkSuccess_AfterFailure_OverwritesPreviousState()
		{
			// Arrange
			var dto = new TestDto();
			dto.SetFailure((int)AuthErrorCode.LogoutUserNotFound, "User not found.");

			// Arrange 時点の失敗状態を確認してから Act
			Assert.False(dto.Success);
			Assert.Equal(1201, dto.Code);
			Assert.Equal("User not found.", dto.Message);

			// Act
			dto.SetSuccess();

			// Assert
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
		}

		// UT-SV-DTOBASE-006
		[Fact]
		public void MarkFail_AfterSuccess_OverwritesPreviousState()
		{
			// Arrange
			var dto = new TestDto();
			dto.SetSuccess(0, "Accepted.");

			// Arrange 時点の成功状態を確認してから Act
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Equal("Accepted.", dto.Message);

			// Act
			dto.SetFailure((int)AuthErrorCode.UnableToOperateDb, "Database error.");

			// Assert
			Assert.False(dto.Success);
			Assert.Equal(1999, dto.Code);
			Assert.Equal("Database error.", dto.Message);
		}

		// テスト専用派生クラス：基底クラスの protected メソッドへ単純委譲する。
		private sealed class TestDto : DtoBase
		{
			public void SetSuccess() => MarkSuccess();

			public void SetSuccess(int code, string? message) => MarkSuccess(code, message);

			public void SetFailure(int code, string message) => MarkFail(code, message);
		}
	}
}