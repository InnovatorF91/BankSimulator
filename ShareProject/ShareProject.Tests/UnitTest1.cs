using ShareProject.Common;

namespace ShareProject.Tests
{
	public class UnitTest1
	{
		[Fact]
		public void CanTransit_UnreviewedToPassed_ReturnsTrue()
		{
			// Arrange
			KYCStatus current = KYCStatus.Unreviewed;
			KYCStatus target = KYCStatus.Passed;

			// Act
			bool result = KycStatusRule.CanTransit(current, target);

			// Assert
			Assert.True(result);
		}
	}
}