using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class LogoutCurrentDeviceResultDtoTests
	{
		// UT-SV-DTOLOGOUTDEVICE-001
		[Fact]
		public void SuccessDto_NoArguments_ReturnsSuccessState()
		{
			// Act
			var dto = LogoutCurrentDeviceResultDto.SuccessDto();

			// Assert
			Assert.IsType<LogoutCurrentDeviceResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
		}

		// UT-SV-DTOLOGOUTDEVICE-002
		[Fact]
		public void Fail_SessionNotFound_ReturnsFailureState()
		{
			// Act
			var dto = LogoutCurrentDeviceResultDto.Fail((int)AuthErrorCode.SessionNotFound, "Session not found.");

			// Assert
			Assert.IsType<LogoutCurrentDeviceResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1301, dto.Code);
			Assert.Equal("Session not found.", dto.Message);
		}

		// UT-SV-DTOLOGOUTDEVICE-003
		[Fact]
		public void Fail_RefreshTokenRevoked_ReturnsFailureState()
		{
			// Act
			var dto = LogoutCurrentDeviceResultDto.Fail((int)AuthErrorCode.RefreshTokenRevoked, "Refresh token is already revoked.");

			// Assert
			Assert.IsType<LogoutCurrentDeviceResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1404, dto.Code);
			Assert.Equal("Refresh token is already revoked.", dto.Message);
		}

		// UT-SV-DTOLOGOUTDEVICE-004
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Act
			var s1 = LogoutCurrentDeviceResultDto.SuccessDto();
			var f1 = LogoutCurrentDeviceResultDto.Fail((int)AuthErrorCode.SessionNotFound, "Session not found.");
			var s2 = LogoutCurrentDeviceResultDto.SuccessDto();
			var f2 = LogoutCurrentDeviceResultDto.Fail((int)AuthErrorCode.RefreshTokenRevoked, "Refresh token is already revoked.");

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
			Assert.Equal(1301, f1.Code);
			Assert.Equal("Session not found.", f1.Message);
			Assert.False(f2.Success);
			Assert.Equal(1404, f2.Code);
			Assert.Equal("Refresh token is already revoked.", f2.Message);
		}
	}
}