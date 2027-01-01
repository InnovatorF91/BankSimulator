using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class ResetPasswordResultDtoTests
	{
		// UT-SV-DTORESETPASSWORD-001
		[Fact]
		public void SuccessDto_ValidMessage_ReturnsSuccessState()
		{
			// Act
			var dto = ResetPasswordResultDto.SuccessDto("Password reset request accepted.");

			// Assert
			Assert.IsType<ResetPasswordResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Equal("Password reset request accepted.", dto.Message);
		}

		// UT-SV-DTORESETPASSWORD-002
		[Fact]
		public void SuccessDto_EmptyMessage_PreservesEmptyMessage()
		{
			// Act
			var dto = ResetPasswordResultDto.SuccessDto(string.Empty);

			// Assert
			Assert.IsType<ResetPasswordResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Equal("", dto.Message);
		}

		// UT-SV-DTORESETPASSWORD-003
		[Fact]
		public void Fail_ResetPasswordLoginIdRequired_ReturnsFailureState()
		{
			// Act
			var dto = ResetPasswordResultDto.Fail((int)AuthErrorCode.ResetPasswordLoginIdRequired, "Login ID is required.");

			// Assert
			Assert.IsType<ResetPasswordResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1801, dto.Code);
			Assert.Equal("Login ID is required.", dto.Message);
		}

		// UT-SV-DTORESETPASSWORD-004
		[Fact]
		public void Fail_ResetPasswordFailed_ReturnsFailureState()
		{
			// Act
			var dto = ResetPasswordResultDto.Fail((int)AuthErrorCode.ResetPasswordFailed, "Failed to send password reset email.");

			// Assert
			Assert.IsType<ResetPasswordResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1802, dto.Code);
			Assert.Equal("Failed to send password reset email.", dto.Message);
		}

		// UT-SV-DTORESETPASSWORD-005
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Act
			var s1 = ResetPasswordResultDto.SuccessDto("Password reset request accepted.");
			var f1 = ResetPasswordResultDto.Fail((int)AuthErrorCode.ResetPasswordLoginIdRequired, "Login ID is required.");
			var s2 = ResetPasswordResultDto.SuccessDto("Another accepted message.");
			var f2 = ResetPasswordResultDto.Fail((int)AuthErrorCode.ResetPasswordFailed, "Failed to send password reset email.");

			// Assert
			Assert.NotSame(s1, s2);
			Assert.NotSame(f1, f2);
			Assert.NotSame(s1, f1);
			Assert.NotSame(s1, f2);
			Assert.NotSame(s2, f1);
			Assert.NotSame(s2, f2);
			Assert.True(s1.Success);
			Assert.Equal(0, s1.Code);
			Assert.Equal("Password reset request accepted.", s1.Message);
			Assert.True(s2.Success);
			Assert.Equal(0, s2.Code);
			Assert.Equal("Another accepted message.", s2.Message);
			Assert.False(f1.Success);
			Assert.Equal(1801, f1.Code);
			Assert.Equal("Login ID is required.", f1.Message);
			Assert.False(f2.Success);
			Assert.Equal(1802, f2.Code);
			Assert.Equal("Failed to send password reset email.", f2.Message);
		}
	}
}