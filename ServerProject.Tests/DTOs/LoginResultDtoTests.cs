using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class LoginResultDtoTests
	{
		// UT-SV-DTOLOGIN-001
		[Fact]
		public void Fail_PasswordInvalid_ReturnsFailureState()
		{
			// Act
			var dto = LoginResultDto.Fail((int)AuthErrorCode.PasswordInvalid, "Invalid password.");

			// Assert
			Assert.IsType<LoginResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1003, dto.Code);
			Assert.Equal("Invalid password.", dto.Message);
			Assert.False(dto.NeedTwoFactor);
			Assert.Null(dto.SessionId);
			Assert.Null(dto.AccessToken);
			Assert.Null(dto.RefreshToken);
		}

		// UT-SV-DTOLOGIN-002
		[Fact]
		public void Fail_UnableToOperateDb_ReturnsFailureState()
		{
			// Act
			var dto = LoginResultDto.Fail((int)AuthErrorCode.UnableToOperateDb, "Login failed due to a database error.");

			// Assert
			Assert.IsType<LoginResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1999, dto.Code);
			Assert.Equal("Login failed due to a database error.", dto.Message);
			Assert.False(dto.NeedTwoFactor);
			Assert.Null(dto.SessionId);
			Assert.Null(dto.AccessToken);
			Assert.Null(dto.RefreshToken);
		}

		// UT-SV-DTOLOGIN-003
		[Fact]
		public void RequireTwoFactor_TwoFactorRequired_ReturnsPendingState()
		{
			// Act
			var dto = LoginResultDto.RequireTwoFactor((int)AuthErrorCode.TwoFactorRequired);

			// Assert
			Assert.IsType<LoginResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1006, dto.Code);
			Assert.Equal("Two-step verification required", dto.Message);
			Assert.True(dto.NeedTwoFactor);
			Assert.Null(dto.SessionId);
			Assert.Null(dto.AccessToken);
			Assert.Null(dto.RefreshToken);
		}

		// UT-SV-DTOLOGIN-004
		[Fact]
		public void SuccessWithSession_ValidSessionId_ReturnsSessionState()
		{
			// Arrange
			var sessionId = Guid.Parse("596d9c54-3d10-4e9a-882b-7d604b9a00a1");

			// Act
			var dto = LoginResultDto.SuccessWithSession(sessionId);

			// Assert
			Assert.IsType<LoginResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.False(dto.NeedTwoFactor);
			Assert.Equal(sessionId, dto.SessionId);
			Assert.Null(dto.AccessToken);
			Assert.Null(dto.RefreshToken);
		}

		// UT-SV-DTOLOGIN-005
		[Fact]
		public void SuccessWithJwt_ValidTokens_ReturnsJwtState()
		{
			// Act
			var dto = LoginResultDto.SuccessWithJwt("access-test-A", "refresh-test-A");

			// Assert
			Assert.IsType<LoginResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.False(dto.NeedTwoFactor);
			Assert.Null(dto.SessionId);
			Assert.Equal("access-test-A", dto.AccessToken);
			Assert.Equal("refresh-test-A", dto.RefreshToken);
		}

		// UT-SV-DTOLOGIN-006
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Arrange
			var sessionId = Guid.Parse("596d9c54-3d10-4e9a-882b-7d604b9a00a1");

			// Act
			var j1 = LoginResultDto.SuccessWithJwt("access-test-A", "refresh-test-A");
			var t = LoginResultDto.RequireTwoFactor((int)AuthErrorCode.TwoFactorRequired);
			var s = LoginResultDto.SuccessWithSession(sessionId);
			var f = LoginResultDto.Fail((int)AuthErrorCode.PasswordInvalid, "Invalid password.");
			var j2 = LoginResultDto.SuccessWithJwt("access-test-B", "refresh-test-B");

			// Assert
			Assert.NotSame(j1, t);
			Assert.NotSame(j1, s);
			Assert.NotSame(j1, f);
			Assert.NotSame(j1, j2);
			Assert.NotSame(t, s);
			Assert.NotSame(t, f);
			Assert.NotSame(t, j2);
			Assert.NotSame(s, f);
			Assert.NotSame(s, j2);
			Assert.NotSame(f, j2);
			Assert.IsType<LoginResultDto>(j1);
			Assert.True(j1.Success);
			Assert.Equal(0, j1.Code);
			Assert.Null(j1.Message);
			Assert.False(j1.NeedTwoFactor);
			Assert.Null(j1.SessionId);
			Assert.Equal("access-test-A", j1.AccessToken);
			Assert.Equal("refresh-test-A", j1.RefreshToken);
			Assert.IsType<LoginResultDto>(t);
			Assert.False(t.Success);
			Assert.Equal(1006, t.Code);
			Assert.Equal("Two-step verification required", t.Message);
			Assert.True(t.NeedTwoFactor);
			Assert.Null(t.SessionId);
			Assert.Null(t.AccessToken);
			Assert.Null(t.RefreshToken);
			Assert.IsType<LoginResultDto>(s);
			Assert.True(s.Success);
			Assert.Equal(0, s.Code);
			Assert.Null(s.Message);
			Assert.False(s.NeedTwoFactor);
			Assert.Equal(sessionId, s.SessionId);
			Assert.Null(s.AccessToken);
			Assert.Null(s.RefreshToken);
			Assert.IsType<LoginResultDto>(f);
			Assert.False(f.Success);
			Assert.Equal(1003, f.Code);
			Assert.Equal("Invalid password.", f.Message);
			Assert.False(f.NeedTwoFactor);
			Assert.Null(f.SessionId);
			Assert.Null(f.AccessToken);
			Assert.Null(f.RefreshToken);
			Assert.IsType<LoginResultDto>(j2);
			Assert.True(j2.Success);
			Assert.Equal(0, j2.Code);
			Assert.Null(j2.Message);
			Assert.False(j2.NeedTwoFactor);
			Assert.Null(j2.SessionId);
			Assert.Equal("access-test-B", j2.AccessToken);
			Assert.Equal("refresh-test-B", j2.RefreshToken);
		}
	}
}