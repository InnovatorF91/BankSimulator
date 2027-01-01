using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class ChangePasswordResultDtoTests
	{
		// UT-SV-DTOCHANGEPASSWORD-001
		[Fact]
		public void SuccessDto_NoArguments_ReturnsSuccessState()
		{
			// Act
			var dto = ChangePasswordResultDto.SuccessDto();

			// Assert
			Assert.IsType<ChangePasswordResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
		}

		// UT-SV-DTOCHANGEPASSWORD-002
		[Fact]
		public void Fail_ChangePasswordOldPasswordInvalid_ReturnsFailureState()
		{
			// Act
			var dto = ChangePasswordResultDto.Fail((int)AuthErrorCode.ChangePasswordOldPasswordInvalid, "Old password is invalid.");

			// Assert
			Assert.IsType<ChangePasswordResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1504, dto.Code);
			Assert.Equal("Old password is invalid.", dto.Message);
		}

		// UT-SV-DTOCHANGEPASSWORD-003
		[Fact]
		public void Fail_ChangePasswordNewPasswordSameAsOld_ReturnsFailureState()
		{
			// Act
			var dto = ChangePasswordResultDto.Fail((int)AuthErrorCode.ChangePasswordNewPasswordSameAsOld, "New password cannot be the same as the old password.");

			// Assert
			Assert.IsType<ChangePasswordResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1505, dto.Code);
			Assert.Equal("New password cannot be the same as the old password.", dto.Message);
		}

		// UT-SV-DTOCHANGEPASSWORD-004
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Act
			var s1 = ChangePasswordResultDto.SuccessDto();
			var f1 = ChangePasswordResultDto.Fail((int)AuthErrorCode.ChangePasswordOldPasswordInvalid, "Old password is invalid.");
			var s2 = ChangePasswordResultDto.SuccessDto();
			var f2 = ChangePasswordResultDto.Fail((int)AuthErrorCode.ChangePasswordNewPasswordSameAsOld, "New password cannot be the same as the old password.");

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
			Assert.Equal(1504, f1.Code);
			Assert.Equal("Old password is invalid.", f1.Message);
			Assert.False(f2.Success);
			Assert.Equal(1505, f2.Code);
			Assert.Equal("New password cannot be the same as the old password.", f2.Message);
		}
	}
}