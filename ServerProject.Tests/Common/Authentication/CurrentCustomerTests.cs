using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Moq;
using ServerProject.Common;

namespace ServerProject.Tests.Common.Authentication
{
	public class CurrentCustomerTests
	{
		private const string UnauthenticatedMessage = "当前请求未通过认证。";
		private const string InvalidCustomerIdMessage = "当前请求的用户信息不完整，无法获取客户ID。";

		// UT-SV-CURAUTH-001
		[Fact]
		public void IsAuthenticated_NullHttpContext_ReturnsFalse()
		{
			// Arrange
			var accessor = CreateAccessor(null);
			ICurrentCustomer sut = new CurrentCustomer(accessor.Object);

			// Act
			var actual = sut.IsAuthenticated;

			// Assert
			Assert.False(actual);
			VerifyAccessor(accessor);
		}

		// UT-SV-CURAUTH-002
		[Fact]
		public void IsAuthenticated_NullUser_ReturnsFalse()
		{
			// Arrange
			// 通常の HttpContext.User 契約外の防御的な状態を明示する。
			var contextMock = new Mock<HttpContext>(MockBehavior.Strict);
			contextMock.SetupGet(x => x.User).Returns((ClaimsPrincipal)null!);
			var accessor = CreateAccessor(contextMock.Object);
			ICurrentCustomer sut = new CurrentCustomer(accessor.Object);

			// Act
			var actual = sut.IsAuthenticated;

			// Assert
			Assert.False(actual);
			contextMock.VerifyGet(x => x.User, Times.Once);
			contextMock.VerifyNoOtherCalls();
			VerifyAccessor(accessor);
		}

		// UT-SV-CURAUTH-003
		[Fact]
		public void IsAuthenticated_NullIdentity_ReturnsFalse()
		{
			// Arrange
			var context = new DefaultHttpContext { User = new ClaimsPrincipal() };
			var accessor = CreateAccessor(context);
			ICurrentCustomer sut = new CurrentCustomer(accessor.Object);

			// Act
			var actual = sut.IsAuthenticated;

			// Assert
			Assert.False(actual);
			VerifyAccessor(accessor);
		}

		// UT-SV-CURAUTH-004
		[Fact]
		public void IsAuthenticated_UnauthenticatedIdentity_ReturnsFalse()
		{
			// Arrange
			var context = CreateUnauthenticatedContext(new Claim("uid", "42"));
			var accessor = CreateAccessor(context);
			ICurrentCustomer sut = new CurrentCustomer(accessor.Object);

			// Act
			var actual = sut.IsAuthenticated;

			// Assert
			Assert.False(actual);
			VerifyAccessor(accessor);
		}

		// UT-SV-CURAUTH-005
		[Fact]
		public void IsAuthenticated_AuthenticatedIdentityWithoutUid_ReturnsTrue()
		{
			// Arrange
			// uid がなくても、認証状態の判定は Identity に従う。
			var context = CreateAuthenticatedContext();
			var accessor = CreateAccessor(context);
			ICurrentCustomer sut = new CurrentCustomer(accessor.Object);

			// Act
			var actual = sut.IsAuthenticated;

			// Assert
			Assert.True(actual);
			VerifyAccessor(accessor);
		}

		// UT-SV-CURAUTH-006
		[Fact]
		public void CustomerId_NullHttpContext_ThrowsInvalidOperationException()
		{
			// Arrange
			var accessor = CreateAccessor(null);
			ICurrentCustomer sut = new CurrentCustomer(accessor.Object);

			// Act
			var actual = Assert.Throws<InvalidOperationException>(() =>
			{
				_ = sut.CustomerId;
			});

			// Assert
			Assert.Equal(UnauthenticatedMessage, actual.Message);
			VerifyAccessor(accessor);
		}

		// UT-SV-CURAUTH-007
		[Fact]
		public void CustomerId_NullUser_ThrowsInvalidOperationException()
		{
			// Arrange
			// 通常の HttpContext.User 契約外の防御的な状態を明示する。
			var contextMock = new Mock<HttpContext>(MockBehavior.Strict);
			contextMock.SetupGet(x => x.User).Returns((ClaimsPrincipal)null!);
			var accessor = CreateAccessor(contextMock.Object);
			ICurrentCustomer sut = new CurrentCustomer(accessor.Object);

			// Act
			var actual = Assert.Throws<InvalidOperationException>(() =>
			{
				_ = sut.CustomerId;
			});

			// Assert
			Assert.Equal(UnauthenticatedMessage, actual.Message);
			contextMock.VerifyGet(x => x.User, Times.Once);
			contextMock.VerifyNoOtherCalls();
			VerifyAccessor(accessor);
		}

		// UT-SV-CURAUTH-008
		[Fact]
		public void CustomerId_NullIdentity_ThrowsInvalidOperationException()
		{
			// Arrange
			var context = new DefaultHttpContext { User = new ClaimsPrincipal() };
			var accessor = CreateAccessor(context);
			ICurrentCustomer sut = new CurrentCustomer(accessor.Object);

			// Act
			var actual = Assert.Throws<InvalidOperationException>(() =>
			{
				_ = sut.CustomerId;
			});

			// Assert
			Assert.Equal(UnauthenticatedMessage, actual.Message);
			VerifyAccessor(accessor);
		}

		// UT-SV-CURAUTH-009
		[Fact]
		public void CustomerId_UnauthenticatedIdentityWithUid_ThrowsInvalidOperationException()
		{
			// Arrange
			// 有効な uid があっても未認証なら顧客 ID を返してはならない。
			var context = CreateUnauthenticatedContext(new Claim("uid", "42"));
			var accessor = CreateAccessor(context);
			ICurrentCustomer sut = new CurrentCustomer(accessor.Object);

			// Act
			var actual = Assert.Throws<InvalidOperationException>(() =>
			{
				_ = sut.CustomerId;
			});

			// Assert
			Assert.Equal(UnauthenticatedMessage, actual.Message);
			VerifyAccessor(accessor);
		}

		// UT-SV-CURAUTH-010
		[Fact]
		public void CustomerId_AuthenticatedWithValidUid_ReturnsCustomerId()
		{
			// Arrange
			using var culture = new InvariantCultureScope();
			// 別種の Claim が先に存在しても uid を取得する。
			var context = CreateAuthenticatedContext(
				new Claim("sub", "99"),
				new Claim("uid", "42"));
			var accessor = CreateAccessor(context);
			ICurrentCustomer sut = new CurrentCustomer(accessor.Object);

			// Act
			var actual = sut.CustomerId;

			// Assert
			Assert.Equal(42, actual);
			VerifyAccessor(accessor);
		}

		// UT-SV-CURAUTH-011
		[Fact]
		public void CustomerId_AuthenticatedWithoutUid_ThrowsInvalidOperationException()
		{
			// Arrange
			var context = CreateAuthenticatedContext(new Claim("sub", "99"));
			var accessor = CreateAccessor(context);
			ICurrentCustomer sut = new CurrentCustomer(accessor.Object);

			// Act
			var actual = Assert.Throws<InvalidOperationException>(() =>
			{
				_ = sut.CustomerId;
			});

			// Assert
			Assert.Equal(InvalidCustomerIdMessage, actual.Message);
			VerifyAccessor(accessor);
		}

		// UT-SV-CURAUTH-012
		[Fact]
		public void CustomerId_NonNumericUid_ThrowsInvalidOperationException()
		{
			// Arrange
			using var culture = new InvariantCultureScope();
			var context = CreateAuthenticatedContext(new Claim("uid", "abc"));
			var accessor = CreateAccessor(context);
			ICurrentCustomer sut = new CurrentCustomer(accessor.Object);

			// Act
			var actual = Assert.Throws<InvalidOperationException>(() =>
			{
				_ = sut.CustomerId;
			});

			// Assert
			Assert.Equal(InvalidCustomerIdMessage, actual.Message);
			VerifyAccessor(accessor);
		}

		// UT-SV-CURAUTH-013
		[Fact]
		public void CustomerId_EmptyUid_ThrowsInvalidOperationException()
		{
			// Arrange
			using var culture = new InvariantCultureScope();
			var context = CreateAuthenticatedContext(new Claim("uid", ""));
			var accessor = CreateAccessor(context);
			ICurrentCustomer sut = new CurrentCustomer(accessor.Object);

			// Act
			var actual = Assert.Throws<InvalidOperationException>(() =>
			{
				_ = sut.CustomerId;
			});

			// Assert
			Assert.Equal(InvalidCustomerIdMessage, actual.Message);
			VerifyAccessor(accessor);
		}

		// UT-SV-CURAUTH-014
		[Fact]
		public void CustomerId_AboveInt32MaxValue_ThrowsInvalidOperationException()
		{
			// Arrange
			using var culture = new InvariantCultureScope();
			var context = CreateAuthenticatedContext(new Claim("uid", "2147483648"));
			var accessor = CreateAccessor(context);
			ICurrentCustomer sut = new CurrentCustomer(accessor.Object);

			// Act
			var actual = Assert.Throws<InvalidOperationException>(() =>
			{
				_ = sut.CustomerId;
			});

			// Assert
			Assert.Equal(InvalidCustomerIdMessage, actual.Message);
			VerifyAccessor(accessor);
		}

		// UT-SV-CURAUTH-015
		[Fact]
		public void CustomerId_BelowInt32MinValue_ThrowsInvalidOperationException()
		{
			// Arrange
			using var culture = new InvariantCultureScope();
			var context = CreateAuthenticatedContext(new Claim("uid", "-2147483649"));
			var accessor = CreateAccessor(context);
			ICurrentCustomer sut = new CurrentCustomer(accessor.Object);

			// Act
			var actual = Assert.Throws<InvalidOperationException>(() =>
			{
				_ = sut.CustomerId;
			});

			// Assert
			Assert.Equal(InvalidCustomerIdMessage, actual.Message);
			VerifyAccessor(accessor);
		}

		// UT-SV-CURAUTH-016
		[Fact]
		public void CustomerId_Int32MaxValue_ReturnsParsedValue()
		{
			// Arrange
			using var culture = new InvariantCultureScope();
			var context = CreateAuthenticatedContext(new Claim("uid", "2147483647"));
			var accessor = CreateAccessor(context);
			ICurrentCustomer sut = new CurrentCustomer(accessor.Object);

			// Act
			var actual = sut.CustomerId;

			// Assert
			Assert.Equal(int.MaxValue, actual);
			VerifyAccessor(accessor);
		}

		// UT-SV-CURAUTH-017
		[Fact]
		public void CustomerId_Int32MinValue_ReturnsParsedValue()
		{
			// Arrange
			using var culture = new InvariantCultureScope();
			// 現行の Int32 変換契約を確認する。業務上有効な顧客 ID であることは保証しない。
			var context = CreateAuthenticatedContext(new Claim("uid", "-2147483648"));
			var accessor = CreateAccessor(context);
			ICurrentCustomer sut = new CurrentCustomer(accessor.Object);

			// Act
			var actual = sut.CustomerId;

			// Assert
			Assert.Equal(int.MinValue, actual);
			VerifyAccessor(accessor);
		}

		// UT-SV-CURAUTH-018
		[Fact]
		public void CustomerId_ZeroUid_ReturnsParsedValue()
		{
			// Arrange
			using var culture = new InvariantCultureScope();
			// 現行の Int32 変換契約を確認する。業務上有効な顧客 ID であることは保証しない。
			var context = CreateAuthenticatedContext(new Claim("uid", "0"));
			var accessor = CreateAccessor(context);
			ICurrentCustomer sut = new CurrentCustomer(accessor.Object);

			// Act
			var actual = sut.CustomerId;

			// Assert
			Assert.Equal(0, actual);
			VerifyAccessor(accessor);
		}

		private static Mock<IHttpContextAccessor> CreateAccessor(HttpContext? context)
		{
			var accessor = new Mock<IHttpContextAccessor>(MockBehavior.Strict);
			accessor.SetupGet(x => x.HttpContext).Returns(context);
			return accessor;
		}

		private static DefaultHttpContext CreateAuthenticatedContext(params Claim[] claims)
		{
			var identity = new ClaimsIdentity(claims, "Session");
			return new DefaultHttpContext { User = new ClaimsPrincipal(identity) };
		}

		private static DefaultHttpContext CreateUnauthenticatedContext(params Claim[] claims)
		{
			var identity = new ClaimsIdentity(claims);
			return new DefaultHttpContext { User = new ClaimsPrincipal(identity) };
		}

		private static void VerifyAccessor(Mock<IHttpContextAccessor> accessor)
		{
			// 認証判定と Claim 取得における HttpContext の再取得を許容しない。
			accessor.VerifyGet(x => x.HttpContext, Times.Once);
			accessor.VerifyNoOtherCalls();
		}

		private sealed class InvariantCultureScope : IDisposable
		{
			private readonly CultureInfo _originalCulture;

			public InvariantCultureScope()
			{
				_originalCulture = CultureInfo.CurrentCulture;
				CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
			}

			public void Dispose()
			{
				// using により例外発生時も元のカルチャを復元する。
				CultureInfo.CurrentCulture = _originalCulture;
			}
		}
	}
}