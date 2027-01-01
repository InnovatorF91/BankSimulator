using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class ConfirmResetPasswordResultDtoTests
	{
		// UT-SV-DTOCONFIRMRESET-001
		[Fact]
		public void SuccessDto_NoArguments_ReturnsSuccessState()
		{
			// Act
			var dto = ConfirmResetPasswordResultDto.SuccessDto();

			// Assert
			Assert.IsType<ConfirmResetPasswordResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
		}

		// UT-SV-DTOCONFIRMRESET-002
		[Fact]
		public void Fail_ConfirmResetPasswordTokenInvalid_ReturnsFailureState()
		{
			// Act
			var dto = ConfirmResetPasswordResultDto.Fail((int)AuthErrorCode.ConfirmResetPasswordTokenInvalid, "Invalid reset token.");

			// Assert
			Assert.IsType<ConfirmResetPasswordResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1901, dto.Code);
			Assert.Equal("Invalid reset token.", dto.Message);
		}

		// UT-SV-DTOCONFIRMRESET-003
		[Fact]
		public void Fail_ConfirmResetPasswordTokenExpired_ReturnsFailureState()
		{
			// Act
			var dto = ConfirmResetPasswordResultDto.Fail((int)AuthErrorCode.ConfirmResetPasswordTokenExpired, "Reset token has expired.");

			// Assert
			Assert.IsType<ConfirmResetPasswordResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1902, dto.Code);
			Assert.Equal("Reset token has expired.", dto.Message);
		}

		// UT-SV-DTOCONFIRMRESET-004
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Act
			var s1 = ConfirmResetPasswordResultDto.SuccessDto();
			var f1 = ConfirmResetPasswordResultDto.Fail((int)AuthErrorCode.ConfirmResetPasswordTokenInvalid, "Invalid reset token.");
			var s2 = ConfirmResetPasswordResultDto.SuccessDto();
			var f2 = ConfirmResetPasswordResultDto.Fail((int)AuthErrorCode.ConfirmResetPasswordTokenExpired, "Reset token has expired.");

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
			Assert.Equal(1901, f1.Code);
			Assert.Equal("Invalid reset token.", f1.Message);
			Assert.False(f2.Success);
			Assert.Equal(1902, f2.Code);
			Assert.Equal("Reset token has expired.", f2.Message);
		}
	}
}