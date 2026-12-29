using ServerProject.Common;

namespace ServerProject.Tests.Common._2FA
{
	public class TwoFactorOptionTests
	{
		// UT-SV-2FA-001
		[Fact]
		public void TwoFactorPendingExpiresAt_Default_ReturnsTenMinutes()
		{
			// Arrange
			ITwoFactorOption option = new TwoFactorOption();

			// Act
			var result = option.TwoFactorPendingExpiresAt;

			// Assert
			Assert.Equal(TimeSpan.FromMinutes(10), result);
		}
	}
}