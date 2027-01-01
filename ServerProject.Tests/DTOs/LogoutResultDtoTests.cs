using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class LogoutResultDtoTests
	{
		// UT-SV-DTOLOGOUT-001
		[Fact]
		public void SuccessDto_NoArguments_ReturnsSuccessState()
		{
			// Act
			var dto = LogoutResultDto.SuccessDto();

			// Assert
			Assert.IsType<LogoutResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
		}

		// UT-SV-DTOLOGOUT-002
		[Fact]
		public void Fail_LogoutUserNotFound_ReturnsFailureState()
		{
			// Act
			var dto = LogoutResultDto.Fail((int)AuthErrorCode.LogoutUserNotFound, "User not found.");

			// Assert
			Assert.IsType<LogoutResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1201, dto.Code);
			Assert.Equal("User not found.", dto.Message);
		}

		// UT-SV-DTOLOGOUT-003
		[Fact]
		public void Fail_UnableToOperateDb_ReturnsFailureState()
		{
			// Act
			var dto = LogoutResultDto.Fail((int)AuthErrorCode.UnableToOperateDb, "Failed to logout due to a database error.");

			// Assert
			Assert.IsType<LogoutResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1999, dto.Code);
			Assert.Equal("Failed to logout due to a database error.", dto.Message);
		}

		// UT-SV-DTOLOGOUT-004
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Act
			var s1 = LogoutResultDto.SuccessDto();
			var f1 = LogoutResultDto.Fail((int)AuthErrorCode.LogoutUserNotFound, "User not found.");
			var s2 = LogoutResultDto.SuccessDto();
			var f2 = LogoutResultDto.Fail((int)AuthErrorCode.UnableToOperateDb, "Failed to logout due to a database error.");

			// Assert
			Assert.NotSame(s1, s2);
			Assert.NotSame(f1, f2);
			Assert.NotSame(s1, f1);
			Assert.NotSame(s1, f2);
			Assert.NotSame(s2, f1);
			Assert.NotSame(s2, f2);
			Assert.True(s1.Success);
			Assert.Equal(0, s1.Code);
			Assert.Null(s1.Message);
			Assert.True(s2.Success);
			Assert.Equal(0, s2.Code);
			Assert.Null(s2.Message);
			Assert.False(f1.Success);
			Assert.Equal(1201, f1.Code);
			Assert.Equal("User not found.", f1.Message);
			Assert.False(f2.Success);
			Assert.Equal(1999, f2.Code);
			Assert.Equal("Failed to logout due to a database error.", f2.Message);
		}
	}
}