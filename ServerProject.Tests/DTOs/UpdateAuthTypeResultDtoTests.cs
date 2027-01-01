using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class UpdateAuthTypeResultDtoTests
	{
		// UT-SV-DTOUPDATEAUTHTYPE-001
		[Fact]
		public void SuccessDto_NoArguments_ReturnsSuccessState()
		{
			// Act
			var dto = UpdateAuthTypeResultDto.SuccessDto();

			// Assert
			Assert.IsType<UpdateAuthTypeResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
		}

		// UT-SV-DTOUPDATEAUTHTYPE-002
		[Fact]
		public void Fail_UpdateAuthTypeUserNotFound_ReturnsFailureState()
		{
			// Act
			var dto = UpdateAuthTypeResultDto.Fail((int)AuthErrorCode.UpdateAuthTypeUserNotFound, "User not found.");

			// Assert
			Assert.IsType<UpdateAuthTypeResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1601, dto.Code);
			Assert.Equal("User not found.", dto.Message);
		}

		// UT-SV-DTOUPDATEAUTHTYPE-003
		[Fact]
		public void Fail_AuthTypeInvalid_ReturnsFailureState()
		{
			// Act
			var dto = UpdateAuthTypeResultDto.Fail((int)AuthErrorCode.AuthTypeInvalid, "Invalid authentication type.");

			// Assert
			Assert.IsType<UpdateAuthTypeResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1099, dto.Code);
			Assert.Equal("Invalid authentication type.", dto.Message);
		}

		// UT-SV-DTOUPDATEAUTHTYPE-004
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Act
			var s1 = UpdateAuthTypeResultDto.SuccessDto();
			var f1 = UpdateAuthTypeResultDto.Fail((int)AuthErrorCode.UpdateAuthTypeUserNotFound, "User not found.");
			var s2 = UpdateAuthTypeResultDto.SuccessDto();
			var f2 = UpdateAuthTypeResultDto.Fail((int)AuthErrorCode.AuthTypeInvalid, "Invalid authentication type.");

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
			Assert.Equal(1601, f1.Code);
			Assert.Equal("User not found.", f1.Message);
			Assert.False(f2.Success);
			Assert.Equal(1099, f2.Code);
			Assert.Equal("Invalid authentication type.", f2.Message);
		}
	}
}