using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class BeginTwoFactorResultDtoTests
	{
		// UT-SV-DTOBEGIN2FA-001
		[Fact]
		public void SuccessDto_ValidValues_ReturnsSuccessState()
		{
			// Arrange
			var expiresAt1 = new DateTime(2027, 1, 1, 10, 5, 0, DateTimeKind.Utc);

			// Act
			var dto = BeginTwoFactorResultDto.SuccessDto("AQIDBAUGBwgJCgsMDQ4PEA==", expiresAt1, "otpauth://totp/BankSimulator:test-one?secret=AEBAGBAFAYDQQCIKBMGA2DQPCA&issuer=BankSimulator");

			// Assert
			Assert.IsType<BeginTwoFactorResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.Equal("AQIDBAUGBwgJCgsMDQ4PEA==", dto.Secret);
			Assert.Equal(expiresAt1, dto.ExpiresAt);
			Assert.Equal("otpauth://totp/BankSimulator:test-one?secret=AEBAGBAFAYDQQCIKBMGA2DQPCA&issuer=BankSimulator", dto.OtpauthUri);
			Assert.Equal(DateTimeKind.Utc, dto.ExpiresAt?.Kind);
		}

		// UT-SV-DTOBEGIN2FA-002
		[Fact]
		public void Fail_TwoFactorBeginFailed_ReturnsFailureState()
		{
			// Act
			var dto = BeginTwoFactorResultDto.Fail((int)AuthErrorCode.TwoFactorBeginFailed, "Failed to begin enabling two-factor authentication.");

			// Assert
			Assert.IsType<BeginTwoFactorResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1101, dto.Code);
			Assert.Equal("Failed to begin enabling two-factor authentication.", dto.Message);
			Assert.Null(dto.Secret);
			Assert.Null(dto.ExpiresAt);
			Assert.Null(dto.OtpauthUri);
		}

		// UT-SV-DTOBEGIN2FA-003
		[Fact]
		public void Fail_UnableToOperateDb_ReturnsFailureState()
		{
			// Act
			var dto = BeginTwoFactorResultDto.Fail((int)AuthErrorCode.UnableToOperateDb, "Failed to begin enabling two-factor authentication due to a database error.");

			// Assert
			Assert.IsType<BeginTwoFactorResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1999, dto.Code);
			Assert.Equal("Failed to begin enabling two-factor authentication due to a database error.", dto.Message);
			Assert.Null(dto.Secret);
			Assert.Null(dto.ExpiresAt);
			Assert.Null(dto.OtpauthUri);
		}

		// UT-SV-DTOBEGIN2FA-004
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Arrange
			var expiresAt1 = new DateTime(2027, 1, 1, 10, 5, 0, DateTimeKind.Utc);
			var expiresAt2 = new DateTime(2027, 1, 2, 12, 30, 0, DateTimeKind.Utc);

			// Act
			var s1 = BeginTwoFactorResultDto.SuccessDto("AQIDBAUGBwgJCgsMDQ4PEA==", expiresAt1, "otpauth://totp/BankSimulator:test-one?secret=AEBAGBAFAYDQQCIKBMGA2DQPCA&issuer=BankSimulator");
			var f1 = BeginTwoFactorResultDto.Fail((int)AuthErrorCode.TwoFactorBeginFailed, "Failed to begin enabling two-factor authentication.");
			var s2 = BeginTwoFactorResultDto.SuccessDto("ERITFBUWFxgZGhscHR4fIA==", expiresAt2, "otpauth://totp/BankSimulator:test-two?secret=CEJBGFAVCYLRQGI2DMOB2HQ7EA&issuer=BankSimulator");
			var f2 = BeginTwoFactorResultDto.Fail((int)AuthErrorCode.UnableToOperateDb, "Failed to begin enabling two-factor authentication due to a database error.");

			// Assert
			Assert.NotSame(s1, f1);
			Assert.NotSame(s1, s2);
			Assert.NotSame(s1, f2);
			Assert.NotSame(f1, s2);
			Assert.NotSame(f1, f2);
			Assert.NotSame(s2, f2);
			Assert.IsType<BeginTwoFactorResultDto>(s1);
			Assert.True(s1.Success);
			Assert.Equal(0, s1.Code);
			Assert.Null(s1.Message);
			Assert.Equal("AQIDBAUGBwgJCgsMDQ4PEA==", s1.Secret);
			Assert.Equal(expiresAt1, s1.ExpiresAt);
			Assert.Equal("otpauth://totp/BankSimulator:test-one?secret=AEBAGBAFAYDQQCIKBMGA2DQPCA&issuer=BankSimulator", s1.OtpauthUri);
			Assert.Equal(DateTimeKind.Utc, s1.ExpiresAt?.Kind);
			Assert.IsType<BeginTwoFactorResultDto>(f1);
			Assert.False(f1.Success);
			Assert.Equal(1101, f1.Code);
			Assert.Equal("Failed to begin enabling two-factor authentication.", f1.Message);
			Assert.Null(f1.Secret);
			Assert.Null(f1.ExpiresAt);
			Assert.Null(f1.OtpauthUri);
			Assert.IsType<BeginTwoFactorResultDto>(s2);
			Assert.True(s2.Success);
			Assert.Equal(0, s2.Code);
			Assert.Null(s2.Message);
			Assert.Equal("ERITFBUWFxgZGhscHR4fIA==", s2.Secret);
			Assert.Equal(expiresAt2, s2.ExpiresAt);
			Assert.Equal("otpauth://totp/BankSimulator:test-two?secret=CEJBGFAVCYLRQGI2DMOB2HQ7EA&issuer=BankSimulator", s2.OtpauthUri);
			Assert.Equal(DateTimeKind.Utc, s2.ExpiresAt?.Kind);
			Assert.IsType<BeginTwoFactorResultDto>(f2);
			Assert.False(f2.Success);
			Assert.Equal(1999, f2.Code);
			Assert.Equal("Failed to begin enabling two-factor authentication due to a database error.", f2.Message);
			Assert.Null(f2.Secret);
			Assert.Null(f2.ExpiresAt);
			Assert.Null(f2.OtpauthUri);
		}
	}
}