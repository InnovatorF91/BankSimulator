using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class DisableTwoFactorResultDtoTests
	{
		// UT-SV-DTODISABLE2FA-001
		[Fact]
		public void SuccessDto_NoArguments_ReturnsSuccessState()
		{
			// Act
			var dto = DisableTwoFactorResultDto.SuccessDto();

			// Assert
			Assert.IsType<DisableTwoFactorResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
		}

		// UT-SV-DTODISABLE2FA-002
		[Fact]
		public void Fail_DisableTwoFactorUserNotFound_ReturnsFailureState()
		{
			// Act
			var dto = DisableTwoFactorResultDto.Fail((int)AuthErrorCode.DisableTwoFactorUserNotFound, "User not found.");

			// Assert
			Assert.IsType<DisableTwoFactorResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1701, dto.Code);
			Assert.Equal("User not found.", dto.Message);
		}

		// UT-SV-DTODISABLE2FA-003
		[Fact]
		public void Fail_DisableTwoFactorInvalidState_ReturnsFailureState()
		{
			// Act
			var dto = DisableTwoFactorResultDto.Fail((int)AuthErrorCode.DisableTwoFactorInvalidState, "Two-factor authentication is not enabled.");

			// Assert
			Assert.IsType<DisableTwoFactorResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1702, dto.Code);
			Assert.Equal("Two-factor authentication is not enabled.", dto.Message);
		}

		// UT-SV-DTODISABLE2FA-004
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Act
			var s1 = DisableTwoFactorResultDto.SuccessDto();
			var f1 = DisableTwoFactorResultDto.Fail((int)AuthErrorCode.DisableTwoFactorUserNotFound, "User not found.");
			var s2 = DisableTwoFactorResultDto.SuccessDto();
			var f2 = DisableTwoFactorResultDto.Fail((int)AuthErrorCode.DisableTwoFactorInvalidState, "Two-factor authentication is not enabled.");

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
			Assert.Equal(1701, f1.Code);
			Assert.Equal("User not found.", f1.Message);
			Assert.False(f2.Success);
			Assert.Equal(1702, f2.Code);
			Assert.Equal("Two-factor authentication is not enabled.", f2.Message);
		}
	}
}