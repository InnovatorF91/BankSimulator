using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class ConfirmEnableTwoFactorResultDtoTests
	{
		// UT-SV-DTOCONFIRM2FA-001
		[Fact]
		public void SuccessDto_NoArguments_ReturnsSuccessState()
		{
			// Act
			var dto = ConfirmEnableTwoFactorResultDto.SuccessDto();

			// Assert
			Assert.IsType<ConfirmEnableTwoFactorResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
		}

		// UT-SV-DTOCONFIRM2FA-002
		[Fact]
		public void Fail_TwoFactorConfirmInvalidState_ReturnsFailureState()
		{
			// Act
			var dto = ConfirmEnableTwoFactorResultDto.Fail((int)AuthErrorCode.TwoFactorConfirmInvalidState, "Invalid state for confirming two-factor authentication.");

			// Assert
			Assert.IsType<ConfirmEnableTwoFactorResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1102, dto.Code);
			Assert.Equal("Invalid state for confirming two-factor authentication.", dto.Message);
		}

		// UT-SV-DTOCONFIRM2FA-003
		[Fact]
		public void Fail_TwoFactorConfirmCodeInvalid_ReturnsFailureState()
		{
			// Act
			var dto = ConfirmEnableTwoFactorResultDto.Fail((int)AuthErrorCode.TwoFactorConfirmCodeInvalid, "Invalid two-factor authentication code.");

			// Assert
			Assert.IsType<ConfirmEnableTwoFactorResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1103, dto.Code);
			Assert.Equal("Invalid two-factor authentication code.", dto.Message);
		}

		// UT-SV-DTOCONFIRM2FA-004
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Act
			var s1 = ConfirmEnableTwoFactorResultDto.SuccessDto();
			var f1 = ConfirmEnableTwoFactorResultDto.Fail((int)AuthErrorCode.TwoFactorConfirmInvalidState, "Invalid state for confirming two-factor authentication.");
			var s2 = ConfirmEnableTwoFactorResultDto.SuccessDto();
			var f2 = ConfirmEnableTwoFactorResultDto.Fail((int)AuthErrorCode.TwoFactorConfirmCodeInvalid, "Invalid two-factor authentication code.");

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
			Assert.Equal(1102, f1.Code);
			Assert.Equal("Invalid state for confirming two-factor authentication.", f1.Message);
			Assert.False(f2.Success);
			Assert.Equal(1103, f2.Code);
			Assert.Equal("Invalid two-factor authentication code.", f2.Message);
		}
	}
}