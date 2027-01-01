using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class RefreshTokenDtoTests
	{
		// UT-SV-DTOREFRESHTOKEN-001
		[Fact]
		public void SuccessDto_ValidTokens_ReturnsSuccessState()
		{
			// Act
			var dto = RefreshTokenDto.SuccessDto("new-access-A", "new-refresh-A");

			// Assert
			Assert.IsType<RefreshTokenDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.Equal("new-access-A", dto.AccessToken);
			Assert.Equal("new-refresh-A", dto.RefreshToken);
		}

		// UT-SV-DTOREFRESHTOKEN-002
		[Fact]
		public void Fail_RefreshTokenInvalid_ReturnsFailureState()
		{
			// Act
			var dto = RefreshTokenDto.Fail((int)AuthErrorCode.RefreshTokenInvalid, "Invalid refresh token.");

			// Assert
			Assert.IsType<RefreshTokenDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1401, dto.Code);
			Assert.Equal("Invalid refresh token.", dto.Message);
			Assert.Equal(string.Empty, dto.AccessToken);
			Assert.Equal(string.Empty, dto.RefreshToken);
		}

		// UT-SV-DTOREFRESHTOKEN-003
		[Fact]
		public void Fail_RefreshTokenExpired_ReturnsFailureState()
		{
			// Act
			var dto = RefreshTokenDto.Fail((int)AuthErrorCode.RefreshTokenExpired, "Refresh token has expired.");

			// Assert
			Assert.IsType<RefreshTokenDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1403, dto.Code);
			Assert.Equal("Refresh token has expired.", dto.Message);
			Assert.Equal(string.Empty, dto.AccessToken);
			Assert.Equal(string.Empty, dto.RefreshToken);
		}

		// UT-SV-DTOREFRESHTOKEN-004
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Act
			var s1 = RefreshTokenDto.SuccessDto("new-access-A", "new-refresh-A");
			var f1 = RefreshTokenDto.Fail((int)AuthErrorCode.RefreshTokenInvalid, "Invalid refresh token.");
			var s2 = RefreshTokenDto.SuccessDto("new-access-B", "new-refresh-B");
			var f2 = RefreshTokenDto.Fail((int)AuthErrorCode.RefreshTokenExpired, "Refresh token has expired.");

			// Assert
			Assert.NotSame(s1, f1);
			Assert.NotSame(s1, s2);
			Assert.NotSame(s1, f2);
			Assert.NotSame(f1, s2);
			Assert.NotSame(f1, f2);
			Assert.NotSame(s2, f2);
			Assert.IsType<RefreshTokenDto>(s1);
			Assert.True(s1.Success);
			Assert.Equal(0, s1.Code);
			Assert.Null(s1.Message);
			Assert.Equal("new-access-A", s1.AccessToken);
			Assert.Equal("new-refresh-A", s1.RefreshToken);
			Assert.IsType<RefreshTokenDto>(f1);
			Assert.False(f1.Success);
			Assert.Equal(1401, f1.Code);
			Assert.Equal("Invalid refresh token.", f1.Message);
			Assert.Equal(string.Empty, f1.AccessToken);
			Assert.Equal(string.Empty, f1.RefreshToken);
			Assert.IsType<RefreshTokenDto>(s2);
			Assert.True(s2.Success);
			Assert.Equal(0, s2.Code);
			Assert.Null(s2.Message);
			Assert.Equal("new-access-B", s2.AccessToken);
			Assert.Equal("new-refresh-B", s2.RefreshToken);
			Assert.IsType<RefreshTokenDto>(f2);
			Assert.False(f2.Success);
			Assert.Equal(1403, f2.Code);
			Assert.Equal("Refresh token has expired.", f2.Message);
			Assert.Equal(string.Empty, f2.AccessToken);
			Assert.Equal(string.Empty, f2.RefreshToken);
		}
	}
}