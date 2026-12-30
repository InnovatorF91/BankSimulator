using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Moq;
using ServerProject.Common;

namespace ServerProject.Tests.Common.JWT
{
	public class JwtProviderTests
	{
		// テスト専用の32バイトの署名鍵。製品の秘密鍵は使用しない。
		private const string TestSecret = "0123456789abcdef0123456789abcdef";

		// UT-SV-JWT-001
		[Fact]
		public void CreateAccessToken_ValidArguments_ReturnsJwtWithExpectedClaims()
		{
			// Arrange
			var crypto = new Mock<ICryptoRepository>(MockBehavior.Strict);
			var time = new Mock<ITimeProvider>(MockBehavior.Strict);
			var mockNow = DateTime.UtcNow.Date.AddDays(1).AddHours(12);
			time.Setup(x => x.Now()).Returns(mockNow);

			IJwtProvider sut = new JwtProvider(TestSecret, crypto.Object, time.Object);

			// Act
			var token = sut.CreateAccessToken(42, 7);

			// Assert
			Assert.False(string.IsNullOrWhiteSpace(token));
			var parts = token.Split('.');
			Assert.Equal(3, parts.Length);
			Assert.All(parts, part => Assert.False(string.IsNullOrWhiteSpace(part)));

			var parsed = new JwtSecurityTokenHandler().ReadJwtToken(token);
			var uid = Assert.Single(parsed.Claims, claim => claim.Type == "uid");
			var version = Assert.Single(parsed.Claims, claim => claim.Type == "ver");

			Assert.Equal("42", uid.Value);
			Assert.Equal("7", version.Value);

			time.Verify(x => x.Now(), Times.Once);
			time.VerifyNoOtherCalls();
			crypto.VerifyNoOtherCalls();
		}

		// UT-SV-JWT-002
		[Fact]
		public void CreateAccessToken_MockedUtcTime_ExpiresAfterThirtyMinutes()
		{
			// Arrange
			var crypto = new Mock<ICryptoRepository>(MockBehavior.Strict);
			var time = new Mock<ITimeProvider>(MockBehavior.Strict);

			// JWT ライブラリの既定 nbf / iat より後の UTC 時刻を設定する。
			// 期待値には固定したモック時刻のみを使用する。
			var mockNow = DateTime.UtcNow.Date.AddDays(1).AddHours(12);
			time.Setup(x => x.Now()).Returns(mockNow);

			IJwtProvider sut = new JwtProvider(TestSecret, crypto.Object, time.Object);
			var expectedExpiration = mockNow.AddMinutes(30);

			// Act
			var token = sut.CreateAccessToken(42, 7);

			// Assert
			var parsed = new JwtSecurityTokenHandler().ReadJwtToken(token);

			Assert.Single(parsed.Claims, claim => claim.Type == "exp");
			Assert.Equal(expectedExpiration, parsed.ValidTo);

			time.Verify(x => x.Now(), Times.Once);
			time.VerifyNoOtherCalls();
			crypto.VerifyNoOtherCalls();
		}

		// UT-SV-JWT-003
		[Fact]
		public void CreateAccessToken_ValidSecret_SignsUsingHmacSha256()
		{
			// Arrange
			var crypto = new Mock<ICryptoRepository>(MockBehavior.Strict);
			var time = new Mock<ITimeProvider>(MockBehavior.Strict);
			var mockNow = DateTime.UtcNow.Date.AddDays(1).AddHours(12);
			time.Setup(x => x.Now()).Returns(mockNow);

			IJwtProvider sut = new JwtProvider(TestSecret, crypto.Object, time.Object);

			// Act
			var token = sut.CreateAccessToken(42, 7);

			// Assert
			Assert.False(string.IsNullOrWhiteSpace(token));
			var parts = token.Split('.');
			Assert.Equal(3, parts.Length);
			Assert.All(parts, part => Assert.False(string.IsNullOrWhiteSpace(part)));

			var parsed = new JwtSecurityTokenHandler().ReadJwtToken(token);
			Assert.Equal("HS256", parsed.Header.Alg);

			// 製品コードの JWT 生成処理を使用せず、署名値を独立して計算する。
			var signingInput = Encoding.ASCII.GetBytes(parts[0] + "." + parts[1]);
			var signature = HMACSHA256.HashData(
				Encoding.UTF8.GetBytes(TestSecret),
				signingInput);
			var expectedSignature = Base64UrlEncoder.Encode(signature);

			Assert.Equal(expectedSignature, parts[2]);

			time.Verify(x => x.Now(), Times.Once);
			time.VerifyNoOtherCalls();
			crypto.VerifyNoOtherCalls();
		}

		// UT-SV-JWT-004
		[Fact]
		public void CreateAccessToken_TimeProviderThrows_PropagatesException()
		{
			// Arrange
			var crypto = new Mock<ICryptoRepository>(MockBehavior.Strict);
			var time = new Mock<ITimeProvider>(MockBehavior.Strict);
			var expectedException = new InvalidOperationException("Simulated clock failure.");

			time.Setup(x => x.Now()).Throws(expectedException);

			IJwtProvider sut = new JwtProvider(TestSecret, crypto.Object, time.Object);

			// Act
			var actual = Assert.Throws<InvalidOperationException>(() => sut.CreateAccessToken(42, 7));

			// Assert
			Assert.Same(expectedException, actual);

			time.Verify(x => x.Now(), Times.Once);
			time.VerifyNoOtherCalls();
			crypto.VerifyNoOtherCalls();
		}

		// UT-SV-JWT-005
		[Fact]
		public void CreateRefreshToken_NoArguments_ReturnsBase64Encoded32Bytes()
		{
			// Arrange
			var crypto = new Mock<ICryptoRepository>(MockBehavior.Strict);
			var time = new Mock<ITimeProvider>(MockBehavior.Strict);

			IJwtProvider sut = new JwtProvider(TestSecret, crypto.Object, time.Object);

			// Act
			var token = sut.CreateRefreshToken();

			// Assert
			AssertBase64Encoded32Bytes(token);

			crypto.VerifyNoOtherCalls();
			time.VerifyNoOtherCalls();
		}

		// UT-SV-JWT-006
		[Fact]
		public void CreateRefreshTokenHash_ValidToken_DelegatesWithRefreshProfile()
		{
			// Arrange
			var crypto = new Mock<ICryptoRepository>(MockBehavior.Strict);
			var time = new Mock<ITimeProvider>(MockBehavior.Strict);

			crypto.Setup(x => x.Hash("rt:sample-refresh-token", HashProfile.RefreshToken))
				.Returns("mock-refresh-hash");

			IJwtProvider sut = new JwtProvider(TestSecret, crypto.Object, time.Object);

			// Act
			var result = sut.CreateRefreshTokenHash("sample-refresh-token");

			// Assert
			Assert.Equal("mock-refresh-hash", result);

			crypto.Verify(x => x.Hash("rt:sample-refresh-token", HashProfile.RefreshToken), Times.Once);
			crypto.VerifyNoOtherCalls();
			time.VerifyNoOtherCalls();
		}

		// UT-SV-JWT-007
		[Fact]
		public void CreateRefreshTokenHash_CryptoThrows_PropagatesException()
		{
			// Arrange
			var crypto = new Mock<ICryptoRepository>(MockBehavior.Strict);
			var time = new Mock<ITimeProvider>(MockBehavior.Strict);
			var expectedException = new InvalidOperationException("Simulated refresh hash failure.");

			crypto.Setup(x => x.Hash("rt:sample-refresh-token", HashProfile.RefreshToken))
				.Throws(expectedException);

			IJwtProvider sut = new JwtProvider(TestSecret, crypto.Object, time.Object);

			// Act
			var actual = Assert.Throws<InvalidOperationException>(
				() => sut.CreateRefreshTokenHash("sample-refresh-token"));

			// Assert
			Assert.Same(expectedException, actual);

			crypto.Verify(x => x.Hash("rt:sample-refresh-token", HashProfile.RefreshToken), Times.Once);
			crypto.VerifyNoOtherCalls();
			time.VerifyNoOtherCalls();
		}

		// UT-SV-JWT-008
		[Fact]
		public void CreatePasswordResetToken_NoArguments_ReturnsBase64Encoded32Bytes()
		{
			// Arrange
			var crypto = new Mock<ICryptoRepository>(MockBehavior.Strict);
			var time = new Mock<ITimeProvider>(MockBehavior.Strict);

			IJwtProvider sut = new JwtProvider(TestSecret, crypto.Object, time.Object);

			// Act
			var token = sut.CreatePasswordResetToken();

			// Assert
			AssertBase64Encoded32Bytes(token);

			crypto.VerifyNoOtherCalls();
			time.VerifyNoOtherCalls();
		}

		// UT-SV-JWT-009
		[Fact]
		public void CreatePasswordResetTokenHash_ValidToken_DelegatesWithPasswordResetProfile()
		{
			// Arrange
			var crypto = new Mock<ICryptoRepository>(MockBehavior.Strict);
			var time = new Mock<ITimeProvider>(MockBehavior.Strict);

			crypto.Setup(x => x.Hash("prt:sample-reset-token", HashProfile.PasswordResetToken))
				.Returns("mock-reset-hash");

			IJwtProvider sut = new JwtProvider(TestSecret, crypto.Object, time.Object);

			// Act
			var result = sut.CreatePasswordResetTokenHash("sample-reset-token");

			// Assert
			Assert.Equal("mock-reset-hash", result);

			crypto.Verify(x => x.Hash("prt:sample-reset-token", HashProfile.PasswordResetToken), Times.Once);
			crypto.VerifyNoOtherCalls();
			time.VerifyNoOtherCalls();
		}

		// UT-SV-JWT-010
		[Fact]
		public void CreatePasswordResetTokenHash_CryptoThrows_PropagatesException()
		{
			// Arrange
			var crypto = new Mock<ICryptoRepository>(MockBehavior.Strict);
			var time = new Mock<ITimeProvider>(MockBehavior.Strict);
			var expectedException = new InvalidOperationException("Simulated reset hash failure.");

			crypto.Setup(x => x.Hash("prt:sample-reset-token", HashProfile.PasswordResetToken))
				.Throws(expectedException);

			IJwtProvider sut = new JwtProvider(TestSecret, crypto.Object, time.Object);

			// Act
			var actual = Assert.Throws<InvalidOperationException>(
				() => sut.CreatePasswordResetTokenHash("sample-reset-token"));

			// Assert
			Assert.Same(expectedException, actual);

			crypto.Verify(x => x.Hash("prt:sample-reset-token", HashProfile.PasswordResetToken), Times.Once);
			crypto.VerifyNoOtherCalls();
			time.VerifyNoOtherCalls();
		}

		private static void AssertBase64Encoded32Bytes(string token)
		{
			// 乱数の具体値ではなく、仕様で定められた出力形式を検証する。
			Assert.False(string.IsNullOrWhiteSpace(token));
			Assert.Equal(44, token.Length);

			var bytes = Convert.FromBase64String(token);

			Assert.Equal(32, bytes.Length);
			Assert.Equal(token, Convert.ToBase64String(bytes));
		}
	}
}