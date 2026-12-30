using TotpUnderTest = ServerProject.Common.Totp;

namespace ServerProject.Tests.Common.Totp
{
	public class TotpTests
	{
		// RFC 4226 Appendix D / RFC 6238 Appendix B の公開テスト用シークレット。
		// 実運用のシークレット、現在時刻、乱数には依存しない。
		private const string TestSecret = "MTIzNDU2Nzg5MDEyMzQ1Njc4OTA=";
		private const string DefaultIssuer = "BankSimulator";
		private const string DefaultAccountName = "alice@example.com";
		private const string CurrentStepCode = "287082";

		// UT-SV-TOTP-001
		[Fact]
		public void BuildTotpUri_Rfc4648_1ByteSecret_ReturnsUnpaddedBase32Uri()
		{
			// Arrange
			// RFC 4648 §10 の固定ベクトル。URI の secret にはパディングを付加しない。
			const string base64Secret = "Zg==";
			const string expectedUri =
				"otpauth://totp/BankSimulator%3Aalice%40example.com?secret=MY" +
				"&issuer=BankSimulator" +
				"&algorithm=SHA1" +
				"&digits=6" +
				"&period=30";

			// Act
			var actual = TotpUnderTest.BuildTotpUri(
				issuer: DefaultIssuer,
				accountName: DefaultAccountName,
				base64Secret: base64Secret);

			// Assert
			Assert.Equal(expectedUri, actual);
		}

		// UT-SV-TOTP-002
		[Fact]
		public void BuildTotpUri_Rfc4648_2ByteSecret_ReturnsUnpaddedBase32Uri()
		{
			// Arrange
			// RFC 4648 §10 の固定ベクトル。URI の secret にはパディングを付加しない。
			const string base64Secret = "Zm8=";
			const string expectedUri =
				"otpauth://totp/BankSimulator%3Aalice%40example.com?secret=MZXQ" +
				"&issuer=BankSimulator" +
				"&algorithm=SHA1" +
				"&digits=6" +
				"&period=30";

			// Act
			var actual = TotpUnderTest.BuildTotpUri(
				issuer: DefaultIssuer,
				accountName: DefaultAccountName,
				base64Secret: base64Secret);

			// Assert
			Assert.Equal(expectedUri, actual);
		}

		// UT-SV-TOTP-003
		[Fact]
		public void BuildTotpUri_Rfc4648_3ByteSecret_ReturnsUnpaddedBase32Uri()
		{
			// Arrange
			// RFC 4648 §10 の固定ベクトル。URI の secret にはパディングを付加しない。
			const string base64Secret = "Zm9v";
			const string expectedUri =
				"otpauth://totp/BankSimulator%3Aalice%40example.com?secret=MZXW6" +
				"&issuer=BankSimulator" +
				"&algorithm=SHA1" +
				"&digits=6" +
				"&period=30";

			// Act
			var actual = TotpUnderTest.BuildTotpUri(
				issuer: DefaultIssuer,
				accountName: DefaultAccountName,
				base64Secret: base64Secret);

			// Assert
			Assert.Equal(expectedUri, actual);
		}

		// UT-SV-TOTP-004
		[Fact]
		public void BuildTotpUri_Rfc4648_4ByteSecret_ReturnsUnpaddedBase32Uri()
		{
			// Arrange
			// RFC 4648 §10 の固定ベクトル。URI の secret にはパディングを付加しない。
			const string base64Secret = "Zm9vYg==";
			const string expectedUri =
				"otpauth://totp/BankSimulator%3Aalice%40example.com?secret=MZXW6YQ" +
				"&issuer=BankSimulator" +
				"&algorithm=SHA1" +
				"&digits=6" +
				"&period=30";

			// Act
			var actual = TotpUnderTest.BuildTotpUri(
				issuer: DefaultIssuer,
				accountName: DefaultAccountName,
				base64Secret: base64Secret);

			// Assert
			Assert.Equal(expectedUri, actual);
		}

		// UT-SV-TOTP-005
		[Fact]
		public void BuildTotpUri_Rfc4648_5ByteSecret_ReturnsUnpaddedBase32Uri()
		{
			// Arrange
			// RFC 4648 §10 の固定ベクトル。URI の secret にはパディングを付加しない。
			const string base64Secret = "Zm9vYmE=";
			const string expectedUri =
				"otpauth://totp/BankSimulator%3Aalice%40example.com?secret=MZXW6YTB" +
				"&issuer=BankSimulator" +
				"&algorithm=SHA1" +
				"&digits=6" +
				"&period=30";

			// Act
			var actual = TotpUnderTest.BuildTotpUri(
				issuer: DefaultIssuer,
				accountName: DefaultAccountName,
				base64Secret: base64Secret);

			// Assert
			Assert.Equal(expectedUri, actual);
		}

		// UT-SV-TOTP-006
		[Fact]
		public void BuildTotpUri_Rfc4648_6ByteSecret_ReturnsUnpaddedBase32Uri()
		{
			// Arrange
			// RFC 4648 §10 の固定ベクトル。URI の secret にはパディングを付加しない。
			const string base64Secret = "Zm9vYmFy";
			const string expectedUri =
				"otpauth://totp/BankSimulator%3Aalice%40example.com?secret=MZXW6YTBOI" +
				"&issuer=BankSimulator" +
				"&algorithm=SHA1" +
				"&digits=6" +
				"&period=30";

			// Act
			var actual = TotpUnderTest.BuildTotpUri(
				issuer: DefaultIssuer,
				accountName: DefaultAccountName,
				base64Secret: base64Secret);

			// Assert
			Assert.Equal(expectedUri, actual);
		}

		// UT-SV-TOTP-007
		[Fact]
		public void BuildTotpUri_BinarySecretAndSpecialCharacters_ReturnsEscapedUri()
		{
			// Arrange
			// 上位ビットを含むバイナリ、予約文字、空白及び日本語の URI エスケープ。
			const string issuer = "Bank & 東京";
			const string accountName = "alice+test@example.com";
			const string base64Secret = "/wCAfwH+";
			const string expectedUri =
				"otpauth://totp/Bank%20%26%20%E6%9D%B1%E4%BA%AC%3Aalice%2Btest%40example.com?secret=74AIA7YB7Y" +
				"&issuer=Bank%20%26%20%E6%9D%B1%E4%BA%AC" +
				"&algorithm=SHA1" +
				"&digits=6" +
				"&period=30";

			// Act
			var actual = TotpUnderTest.BuildTotpUri(
				issuer: issuer,
				accountName: accountName,
				base64Secret: base64Secret);

			// Assert
			Assert.Equal(expectedUri, actual);
		}

		// UT-SV-TOTP-008
		[Fact]
		public void BuildTotpUri_EightDigitsOneSecondLowercaseSha1_ReturnsCanonicalUri()
		{
			// Arrange
			const int digits = 8;
			const int period = 1;
			const string algorithm = "sha1";
			const string expectedUri =
				"otpauth://totp/BankSimulator%3Aalice%40example.com?secret=GEZDGNBVGY3TQOJQGEZDGNBVGY3TQOJQ" +
				"&issuer=BankSimulator" +
				"&algorithm=SHA1" +
				"&digits=8" +
				"&period=1";

			// Act
			var actual = TotpUnderTest.BuildTotpUri(
				issuer: DefaultIssuer,
				accountName: DefaultAccountName,
				base64Secret: TestSecret,
				digits: digits,
				period: period,
				algorithm: algorithm);

			// Assert
			Assert.Equal(expectedUri, actual);
		}

		// UT-SV-TOTP-009
		[Fact]
		public void BuildTotpUri_IssuerNull_ThrowsArgumentException()
		{
			// Arrange
			string issuer = null!;

			// Act
			Action act = () => TotpUnderTest.BuildTotpUri(
				issuer: issuer,
				accountName: DefaultAccountName,
				base64Secret: TestSecret);

			// Assert
			Assert.Throws<ArgumentException>("issuer", act);
		}

		// UT-SV-TOTP-010
		[Fact]
		public void BuildTotpUri_IssuerEmpty_ThrowsArgumentException()
		{
			// Arrange
			const string issuer = "";

			// Act
			Action act = () => TotpUnderTest.BuildTotpUri(
				issuer: issuer,
				accountName: DefaultAccountName,
				base64Secret: TestSecret);

			// Assert
			Assert.Throws<ArgumentException>("issuer", act);
		}

		// UT-SV-TOTP-011
		[Fact]
		public void BuildTotpUri_IssuerWhitespace_ThrowsArgumentException()
		{
			// Arrange
			const string issuer = " \t";

			// Act
			Action act = () => TotpUnderTest.BuildTotpUri(
				issuer: issuer,
				accountName: DefaultAccountName,
				base64Secret: TestSecret);

			// Assert
			Assert.Throws<ArgumentException>("issuer", act);
		}

		// UT-SV-TOTP-012
		[Fact]
		public void BuildTotpUri_AccountNameNull_ThrowsArgumentException()
		{
			// Arrange
			string accountName = null!;

			// Act
			Action act = () => TotpUnderTest.BuildTotpUri(
				issuer: DefaultIssuer,
				accountName: accountName,
				base64Secret: TestSecret);

			// Assert
			Assert.Throws<ArgumentException>("accountName", act);
		}

		// UT-SV-TOTP-013
		[Fact]
		public void BuildTotpUri_AccountNameEmpty_ThrowsArgumentException()
		{
			// Arrange
			const string accountName = "";

			// Act
			Action act = () => TotpUnderTest.BuildTotpUri(
				issuer: DefaultIssuer,
				accountName: accountName,
				base64Secret: TestSecret);

			// Assert
			Assert.Throws<ArgumentException>("accountName", act);
		}

		// UT-SV-TOTP-014
		[Fact]
		public void BuildTotpUri_AccountNameWhitespace_ThrowsArgumentException()
		{
			// Arrange
			const string accountName = " \t";

			// Act
			Action act = () => TotpUnderTest.BuildTotpUri(
				issuer: DefaultIssuer,
				accountName: accountName,
				base64Secret: TestSecret);

			// Assert
			Assert.Throws<ArgumentException>("accountName", act);
		}

		// UT-SV-TOTP-015
		[Fact]
		public void BuildTotpUri_Base64SecretNull_ThrowsArgumentException()
		{
			// Arrange
			string base64Secret = null!;

			// Act
			Action act = () => TotpUnderTest.BuildTotpUri(
				issuer: DefaultIssuer,
				accountName: DefaultAccountName,
				base64Secret: base64Secret);

			// Assert
			Assert.Throws<ArgumentException>("base64Secret", act);
		}

		// UT-SV-TOTP-016
		[Fact]
		public void BuildTotpUri_Base64SecretEmpty_ThrowsArgumentException()
		{
			// Arrange
			const string base64Secret = "";

			// Act
			Action act = () => TotpUnderTest.BuildTotpUri(
				issuer: DefaultIssuer,
				accountName: DefaultAccountName,
				base64Secret: base64Secret);

			// Assert
			Assert.Throws<ArgumentException>("base64Secret", act);
		}

		// UT-SV-TOTP-017
		[Fact]
		public void BuildTotpUri_Base64SecretWhitespace_ThrowsArgumentException()
		{
			// Arrange
			const string base64Secret = " \t";

			// Act
			Action act = () => TotpUnderTest.BuildTotpUri(
				issuer: DefaultIssuer,
				accountName: DefaultAccountName,
				base64Secret: base64Secret);

			// Assert
			Assert.Throws<ArgumentException>("base64Secret", act);
		}

		// UT-SV-TOTP-018
		[Fact]
		public void BuildTotpUri_MalformedSecret_ThrowsFormatException()
		{
			// Arrange
			const string base64Secret = "%%%";

			// Act
			Action act = () => TotpUnderTest.BuildTotpUri(
				issuer: DefaultIssuer,
				accountName: DefaultAccountName,
				base64Secret: base64Secret);

			// Assert
			Assert.Throws<FormatException>(act);
		}

		// UT-SV-TOTP-019
		[Fact]
		public void BuildTotpUri_DigitsBelowSix_ThrowsArgumentOutOfRangeException()
		{
			// Arrange
			const int digits = 5;

			// Act
			Action act = () => TotpUnderTest.BuildTotpUri(
				issuer: DefaultIssuer,
				accountName: DefaultAccountName,
				base64Secret: TestSecret,
				digits: digits);

			// Assert
			Assert.Throws<ArgumentOutOfRangeException>("digits", act);
		}

		// UT-SV-TOTP-020
		[Fact]
		public void BuildTotpUri_DigitsBetweenSixAndEight_ThrowsArgumentOutOfRangeException()
		{
			// Arrange
			const int digits = 7;

			// Act
			Action act = () => TotpUnderTest.BuildTotpUri(
				issuer: DefaultIssuer,
				accountName: DefaultAccountName,
				base64Secret: TestSecret,
				digits: digits);

			// Assert
			Assert.Throws<ArgumentOutOfRangeException>("digits", act);
		}

		// UT-SV-TOTP-021
		[Fact]
		public void BuildTotpUri_DigitsAboveEight_ThrowsArgumentOutOfRangeException()
		{
			// Arrange
			const int digits = 9;

			// Act
			Action act = () => TotpUnderTest.BuildTotpUri(
				issuer: DefaultIssuer,
				accountName: DefaultAccountName,
				base64Secret: TestSecret,
				digits: digits);

			// Assert
			Assert.Throws<ArgumentOutOfRangeException>("digits", act);
		}

		// UT-SV-TOTP-022
		[Fact]
		public void BuildTotpUri_PeriodZero_ThrowsArgumentOutOfRangeException()
		{
			// Arrange
			const int period = 0;

			// Act
			Action act = () => TotpUnderTest.BuildTotpUri(
				issuer: DefaultIssuer,
				accountName: DefaultAccountName,
				base64Secret: TestSecret,
				period: period);

			// Assert
			Assert.Throws<ArgumentOutOfRangeException>("period", act);
		}

		// UT-SV-TOTP-023
		[Fact]
		public void BuildTotpUri_PeriodNegative_ThrowsArgumentOutOfRangeException()
		{
			// Arrange
			const int period = -1;

			// Act
			Action act = () => TotpUnderTest.BuildTotpUri(
				issuer: DefaultIssuer,
				accountName: DefaultAccountName,
				base64Secret: TestSecret,
				period: period);

			// Assert
			Assert.Throws<ArgumentOutOfRangeException>("period", act);
		}

		// UT-SV-TOTP-024
		[Fact]
		public void BuildTotpUri_AlgorithmUnsupported_ThrowsArgumentException()
		{
			// Arrange
			const string algorithm = "SHA256";

			// Act
			Action act = () => TotpUnderTest.BuildTotpUri(
				issuer: DefaultIssuer,
				accountName: DefaultAccountName,
				base64Secret: TestSecret,
				algorithm: algorithm);

			// Assert
			Assert.Throws<ArgumentException>("algorithm", act);
		}

		// UT-SV-TOTP-025
		[Fact]
		public void BuildTotpUri_AlgorithmNull_ThrowsArgumentException()
		{
			// Arrange
			string algorithm = null!;

			// Act
			Action act = () => TotpUnderTest.BuildTotpUri(
				issuer: DefaultIssuer,
				accountName: DefaultAccountName,
				base64Secret: TestSecret,
				algorithm: algorithm);

			// Assert
			Assert.Throws<ArgumentException>("algorithm", act);
		}

		// UT-SV-TOTP-026
		[Fact]
		public void BuildTotpUri_AlgorithmEmpty_ThrowsArgumentException()
		{
			// Arrange
			const string algorithm = "";

			// Act
			Action act = () => TotpUnderTest.BuildTotpUri(
				issuer: DefaultIssuer,
				accountName: DefaultAccountName,
				base64Secret: TestSecret,
				algorithm: algorithm);

			// Assert
			Assert.Throws<ArgumentException>("algorithm", act);
		}

		// UT-SV-TOTP-027
		[Fact]
		public void BuildTotpUri_AlgorithmWhitespace_ThrowsArgumentException()
		{
			// Arrange
			const string algorithm = " ";

			// Act
			Action act = () => TotpUnderTest.BuildTotpUri(
				issuer: DefaultIssuer,
				accountName: DefaultAccountName,
				base64Secret: TestSecret,
				algorithm: algorithm);

			// Assert
			Assert.Throws<ArgumentException>("algorithm", act);
		}

		// UT-SV-TOTP-028
		[Fact]
		public void VerifyCodeFromBase64Secret_Rfc6238Sha1At59_ReturnsTrue()
		{
			// Arrange
			// RFC 6238 Appendix B: SHA1 / 8桁の固定ベクトル。
			const string code = "94287082";
			var now = DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime;
			const int digits = 8;
			const int allowedDriftSteps = 0;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: code,
				now: now,
				digits: digits,
				allowedDriftSteps: allowedDriftSteps);

			// Assert
			Assert.True(actual);
		}

		// UT-SV-TOTP-029
		[Fact]
		public void VerifyCodeFromBase64Secret_Rfc6238Sha1At1111111109_ReturnsTrue()
		{
			// Arrange
			// RFC 6238 Appendix B: SHA1 / 8桁の固定ベクトル。
			const string code = "07081804";
			var now = DateTimeOffset.FromUnixTimeSeconds(1111111109).UtcDateTime;
			const int digits = 8;
			const int allowedDriftSteps = 0;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: code,
				now: now,
				digits: digits,
				allowedDriftSteps: allowedDriftSteps);

			// Assert
			Assert.True(actual);
		}

		// UT-SV-TOTP-030
		[Fact]
		public void VerifyCodeFromBase64Secret_Rfc6238Sha1At1111111111_ReturnsTrue()
		{
			// Arrange
			// RFC 6238 Appendix B: SHA1 / 8桁の固定ベクトル。
			const string code = "14050471";
			var now = DateTimeOffset.FromUnixTimeSeconds(1111111111).UtcDateTime;
			const int digits = 8;
			const int allowedDriftSteps = 0;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: code,
				now: now,
				digits: digits,
				allowedDriftSteps: allowedDriftSteps);

			// Assert
			Assert.True(actual);
		}

		// UT-SV-TOTP-031
		[Fact]
		public void VerifyCodeFromBase64Secret_Rfc6238Sha1At1234567890_ReturnsTrue()
		{
			// Arrange
			// RFC 6238 Appendix B: SHA1 / 8桁の固定ベクトル。
			const string code = "89005924";
			var now = DateTimeOffset.FromUnixTimeSeconds(1234567890).UtcDateTime;
			const int digits = 8;
			const int allowedDriftSteps = 0;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: code,
				now: now,
				digits: digits,
				allowedDriftSteps: allowedDriftSteps);

			// Assert
			Assert.True(actual);
		}

		// UT-SV-TOTP-032
		[Fact]
		public void VerifyCodeFromBase64Secret_Rfc6238Sha1At2000000000_ReturnsTrue()
		{
			// Arrange
			// RFC 6238 Appendix B: SHA1 / 8桁の固定ベクトル。
			const string code = "69279037";
			var now = DateTimeOffset.FromUnixTimeSeconds(2000000000).UtcDateTime;
			const int digits = 8;
			const int allowedDriftSteps = 0;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: code,
				now: now,
				digits: digits,
				allowedDriftSteps: allowedDriftSteps);

			// Assert
			Assert.True(actual);
		}

		// UT-SV-TOTP-033
		[Fact]
		public void VerifyCodeFromBase64Secret_Rfc6238Sha1At20000000000_ReturnsTrue()
		{
			// Arrange
			// RFC 6238 Appendix B: SHA1 / 8桁の固定ベクトル。
			const string code = "65353130";
			var now = DateTimeOffset.FromUnixTimeSeconds(20000000000).UtcDateTime;
			const int digits = 8;
			const int allowedDriftSteps = 0;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: code,
				now: now,
				digits: digits,
				allowedDriftSteps: allowedDriftSteps);

			// Assert
			Assert.True(actual);
		}

		// UT-SV-TOTP-034
		[Fact]
		public void VerifyCodeFromBase64Secret_SixDigitsWithLeadingZero_ReturnsTrue()
		{
			// Arrange
			// 8桁の RFC 期待値 07081804 の下位6桁。先頭ゼロを保持する。
			const string code = "081804";
			var now = DateTimeOffset.FromUnixTimeSeconds(1111111109).UtcDateTime;
			const int allowedDriftSteps = 0;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: code,
				now: now,
				allowedDriftSteps: allowedDriftSteps);

			// Assert
			Assert.True(actual);
		}

		// UT-SV-TOTP-035
		[Fact]
		public void VerifyCodeFromBase64Secret_DefaultArgumentsCurrentStep_ReturnsTrue()
		{
			// Arrange
			var now = DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: CurrentStepCode,
				now: now);

			// Assert
			Assert.True(actual);
		}

		// UT-SV-TOTP-036
		[Fact]
		public void VerifyCodeFromBase64Secret_PreviousStepWithinDefaultDrift_ReturnsTrue()
		{
			// Arrange
			// Unix秒90はステップ3。既定の許容窓はステップ2～4。
			const string code = "359152";
			var now = DateTimeOffset.FromUnixTimeSeconds(90).UtcDateTime;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: code,
				now: now);

			// Assert
			Assert.True(actual);
		}

		// UT-SV-TOTP-037
		[Fact]
		public void VerifyCodeFromBase64Secret_NextStepWithinDefaultDrift_ReturnsTrue()
		{
			// Arrange
			// Unix秒90はステップ3。既定の許容窓はステップ2～4。
			const string code = "338314";
			var now = DateTimeOffset.FromUnixTimeSeconds(90).UtcDateTime;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: code,
				now: now);

			// Assert
			Assert.True(actual);
		}

		// UT-SV-TOTP-038
		[Fact]
		public void VerifyCodeFromBase64Secret_PreviousStepOutsideDefaultDrift_ReturnsFalse()
		{
			// Arrange
			// Unix秒90はステップ3。既定の許容窓はステップ2～4。
			var now = DateTimeOffset.FromUnixTimeSeconds(90).UtcDateTime;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: CurrentStepCode,
				now: now);

			// Assert
			Assert.False(actual);
		}

		// UT-SV-TOTP-039
		[Fact]
		public void VerifyCodeFromBase64Secret_NextStepOutsideDefaultDrift_ReturnsFalse()
		{
			// Arrange
			// Unix秒90はステップ3。既定の許容窓はステップ2～4。
			const string code = "254676";
			var now = DateTimeOffset.FromUnixTimeSeconds(90).UtcDateTime;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: code,
				now: now);

			// Assert
			Assert.False(actual);
		}

		// UT-SV-TOTP-040
		[Fact]
		public void VerifyCodeFromBase64Secret_ZeroDriftPreviousStep_ReturnsFalse()
		{
			// Arrange
			// Unix秒90はステップ3。既定の許容窓はステップ2～4。
			const string code = "359152";
			var now = DateTimeOffset.FromUnixTimeSeconds(90).UtcDateTime;
			const int allowedDriftSteps = 0;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: code,
				now: now,
				allowedDriftSteps: allowedDriftSteps);

			// Assert
			Assert.False(actual);
		}

		// UT-SV-TOTP-041
		[Fact]
		public void VerifyCodeFromBase64Secret_TwoDriftStepsPreviousSecondStep_ReturnsTrue()
		{
			// Arrange
			// Unix秒90はステップ3。既定の許容窓はステップ2～4。
			var now = DateTimeOffset.FromUnixTimeSeconds(90).UtcDateTime;
			const int allowedDriftSteps = 2;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: CurrentStepCode,
				now: now,
				allowedDriftSteps: allowedDriftSteps);

			// Assert
			Assert.True(actual);
		}

		// UT-SV-TOTP-042
		[Fact]
		public void VerifyCodeFromBase64Secret_ImmediatelyBeforeStepBoundary_ReturnsTrue()
		{
			// Arrange
			// 30秒周期の切替境界。ドリフトを0に固定し、当該ステップのみを照合する。
			var now = DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime;
			const int allowedDriftSteps = 0;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: CurrentStepCode,
				now: now,
				allowedDriftSteps: allowedDriftSteps);

			// Assert
			Assert.True(actual);
		}

		// UT-SV-TOTP-043
		[Fact]
		public void VerifyCodeFromBase64Secret_AtStepBoundaryCurrentCode_ReturnsTrue()
		{
			// Arrange
			// 30秒周期の切替境界。ドリフトを0に固定し、当該ステップのみを照合する。
			const string code = "359152";
			var now = DateTimeOffset.FromUnixTimeSeconds(60).UtcDateTime;
			const int allowedDriftSteps = 0;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: code,
				now: now,
				allowedDriftSteps: allowedDriftSteps);

			// Assert
			Assert.True(actual);
		}

		// UT-SV-TOTP-044
		[Fact]
		public void VerifyCodeFromBase64Secret_AtStepBoundaryOldCode_ReturnsFalse()
		{
			// Arrange
			// 30秒周期の切替境界。ドリフトを0に固定し、当該ステップのみを照合する。
			var now = DateTimeOffset.FromUnixTimeSeconds(60).UtcDateTime;
			const int allowedDriftSteps = 0;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: CurrentStepCode,
				now: now,
				allowedDriftSteps: allowedDriftSteps);

			// Assert
			Assert.False(actual);
		}

		// UT-SV-TOTP-045
		[Fact]
		public void VerifyCodeFromBase64Secret_OneSecondPeriod_ReturnsTrue()
		{
			// Arrange
			var now = DateTimeOffset.FromUnixTimeSeconds(1).UtcDateTime;
			const int periodSeconds = 1;
			const int allowedDriftSteps = 0;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: CurrentStepCode,
				now: now,
				periodSeconds: periodSeconds,
				allowedDriftSteps: allowedDriftSteps);

			// Assert
			Assert.True(actual);
		}

		// UT-SV-TOTP-046
		[Fact]
		public void VerifyCodeFromBase64Secret_IncorrectSixDigitCode_ReturnsFalse()
		{
			// Arrange
			const string code = "000000";
			var now = DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: code,
				now: now);

			// Assert
			Assert.False(actual);
		}

		// UT-SV-TOTP-047
		[Fact]
		public void VerifyCodeFromBase64Secret_DifferentSecret_ReturnsFalse()
		{
			// Arrange
			const string base64Secret = "MTIzNDU2Nzg5MDEyMzQ1Njc4OTE=";
			var now = DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: base64Secret,
				code: CurrentStepCode,
				now: now);

			// Assert
			Assert.False(actual);
		}

		// UT-SV-TOTP-048
		[Fact]
		public void VerifyCodeFromBase64Secret_Base64SecretNull_ReturnsFalse()
		{
			// Arrange
			string base64Secret = null!;
			var now = DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: base64Secret,
				code: CurrentStepCode,
				now: now);

			// Assert
			Assert.False(actual);
		}

		// UT-SV-TOTP-049
		[Fact]
		public void VerifyCodeFromBase64Secret_Base64SecretEmpty_ReturnsFalse()
		{
			// Arrange
			const string base64Secret = "";
			var now = DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: base64Secret,
				code: CurrentStepCode,
				now: now);

			// Assert
			Assert.False(actual);
		}

		// UT-SV-TOTP-050
		[Fact]
		public void VerifyCodeFromBase64Secret_Base64SecretWhitespace_ReturnsFalse()
		{
			// Arrange
			const string base64Secret = " \t";
			var now = DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: base64Secret,
				code: CurrentStepCode,
				now: now);

			// Assert
			Assert.False(actual);
		}

		// UT-SV-TOTP-051
		[Fact]
		public void VerifyCodeFromBase64Secret_CodeNull_ReturnsFalse()
		{
			// Arrange
			string code = null!;
			var now = DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: code,
				now: now);

			// Assert
			Assert.False(actual);
		}

		// UT-SV-TOTP-052
		[Fact]
		public void VerifyCodeFromBase64Secret_CodeEmpty_ReturnsFalse()
		{
			// Arrange
			const string code = "";
			var now = DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: code,
				now: now);

			// Assert
			Assert.False(actual);
		}

		// UT-SV-TOTP-053
		[Fact]
		public void VerifyCodeFromBase64Secret_CodeWhitespace_ReturnsFalse()
		{
			// Arrange
			const string code = " \t";
			var now = DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: code,
				now: now);

			// Assert
			Assert.False(actual);
		}

		// UT-SV-TOTP-054
		[Fact]
		public void VerifyCodeFromBase64Secret_TooShortCode_ReturnsFalse()
		{
			// Arrange
			const string code = "28708";
			var now = DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: code,
				now: now);

			// Assert
			Assert.False(actual);
		}

		// UT-SV-TOTP-055
		[Fact]
		public void VerifyCodeFromBase64Secret_TooLongCode_ReturnsFalse()
		{
			// Arrange
			const string code = "2870820";
			var now = DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: code,
				now: now);

			// Assert
			Assert.False(actual);
		}

		// UT-SV-TOTP-056
		[Fact]
		public void VerifyCodeFromBase64Secret_AsciiBelowZero_ReturnsFalse()
		{
			// Arrange
			const string code = "28708-";
			var now = DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: code,
				now: now);

			// Assert
			Assert.False(actual);
		}

		// UT-SV-TOTP-057
		[Fact]
		public void VerifyCodeFromBase64Secret_AsciiAboveNine_ReturnsFalse()
		{
			// Arrange
			const string code = "28708A";
			var now = DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: code,
				now: now);

			// Assert
			Assert.False(actual);
		}

		// UT-SV-TOTP-058
		[Fact]
		public void VerifyCodeFromBase64Secret_FullwidthDigits_ReturnsFalse()
		{
			// Arrange
			const string code = "２８７０８２";
			var now = DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: code,
				now: now);

			// Assert
			Assert.False(actual);
		}

		// UT-SV-TOTP-059
		[Fact]
		public void VerifyCodeFromBase64Secret_EmbeddedSeparator_ReturnsFalse()
		{
			// Arrange
			// 以前の文字除去処理なら有効となるコードも、そのままでは拒否する。
			const string code = "287-082";
			var now = DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: code,
				now: now);

			// Assert
			Assert.False(actual);
		}

		// UT-SV-TOTP-060
		[Fact]
		public void VerifyCodeFromBase64Secret_LeadingWhitespace_ReturnsFalse()
		{
			// Arrange
			// 以前の文字除去処理なら有効となるコードも、そのままでは拒否する。
			const string code = " 287082";
			var now = DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: code,
				now: now);

			// Assert
			Assert.False(actual);
		}

		// UT-SV-TOTP-061
		[Fact]
		public void VerifyCodeFromBase64Secret_AppendedLetter_ReturnsFalse()
		{
			// Arrange
			// 以前の文字除去処理なら有効となるコードも、そのままでは拒否する。
			const string code = "287082x";
			var now = DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime;

			// Act
			var actual = TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: code,
				now: now);

			// Assert
			Assert.False(actual);
		}

		// UT-SV-TOTP-062
		[Fact]
		public void VerifyCodeFromBase64Secret_MalformedSecret_ThrowsFormatException()
		{
			// Arrange
			const string base64Secret = "%%%";
			var now = DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime;

			// Act
			Action act = () => TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: base64Secret,
				code: CurrentStepCode,
				now: now);

			// Assert
			Assert.Throws<FormatException>(act);
		}

		// UT-SV-TOTP-063
		[Fact]
		public void VerifyCodeFromBase64Secret_DigitsBelowSix_ThrowsArgumentOutOfRangeException()
		{
			// Arrange
			var now = DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime;
			const int digits = 5;

			// Act
			Action act = () => TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: CurrentStepCode,
				now: now,
				digits: digits);

			// Assert
			Assert.Throws<ArgumentOutOfRangeException>("digits", act);
		}

		// UT-SV-TOTP-064
		[Fact]
		public void VerifyCodeFromBase64Secret_DigitsBetweenSixAndEight_ThrowsArgumentOutOfRangeException()
		{
			// Arrange
			var now = DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime;
			const int digits = 7;

			// Act
			Action act = () => TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: CurrentStepCode,
				now: now,
				digits: digits);

			// Assert
			Assert.Throws<ArgumentOutOfRangeException>("digits", act);
		}

		// UT-SV-TOTP-065
		[Fact]
		public void VerifyCodeFromBase64Secret_DigitsAboveEight_ThrowsArgumentOutOfRangeException()
		{
			// Arrange
			var now = DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime;
			const int digits = 9;

			// Act
			Action act = () => TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: CurrentStepCode,
				now: now,
				digits: digits);

			// Assert
			Assert.Throws<ArgumentOutOfRangeException>("digits", act);
		}

		// UT-SV-TOTP-066
		[Fact]
		public void VerifyCodeFromBase64Secret_PeriodZero_ThrowsArgumentOutOfRangeException()
		{
			// Arrange
			var now = DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime;
			const int periodSeconds = 0;

			// Act
			Action act = () => TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: CurrentStepCode,
				now: now,
				periodSeconds: periodSeconds);

			// Assert
			Assert.Throws<ArgumentOutOfRangeException>("periodSeconds", act);
		}

		// UT-SV-TOTP-067
		[Fact]
		public void VerifyCodeFromBase64Secret_PeriodNegative_ThrowsArgumentOutOfRangeException()
		{
			// Arrange
			var now = DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime;
			const int periodSeconds = -1;

			// Act
			Action act = () => TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: CurrentStepCode,
				now: now,
				periodSeconds: periodSeconds);

			// Assert
			Assert.Throws<ArgumentOutOfRangeException>("periodSeconds", act);
		}

		// UT-SV-TOTP-068
		[Fact]
		public void VerifyCodeFromBase64Secret_NegativeDrift_ThrowsArgumentOutOfRangeException()
		{
			// Arrange
			var now = DateTimeOffset.FromUnixTimeSeconds(59).UtcDateTime;
			const int allowedDriftSteps = -1;

			// Act
			Action act = () => TotpUnderTest.VerifyCodeFromBase64Secret(
				base64Secret: TestSecret,
				code: CurrentStepCode,
				now: now,
				allowedDriftSteps: allowedDriftSteps);

			// Assert
			Assert.Throws<ArgumentOutOfRangeException>("allowedDriftSteps", act);
		}
	}
}