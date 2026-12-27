using ShareProject.Common;

namespace ShareProject.Tests.Common.Rules
{
	public class KycStatusRuleTests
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

		[Fact]
		public void CanTransit_UnreviewedToRefused_ReturnsTrue()
		{
			// Arrange
			KYCStatus current = KYCStatus.Unreviewed;
			KYCStatus target = KYCStatus.Refused;

			// Act
			bool result = KycStatusRule.CanTransit(current, target);

			// Assert
			Assert.True(result);
		}

		[Fact]
		public void CanTransit_PassedToRefused_ReturnsTrue()
		{
			// Arrange
			KYCStatus current = KYCStatus.Passed;
			KYCStatus target = KYCStatus.Refused;

			// Act
			bool result = KycStatusRule.CanTransit(current, target);

			// Assert
			Assert.True(result);
		}

		[Fact]
		public void CanTransit_RefusedToPassed_ReturnsTrue()
		{
			// Arrange
			KYCStatus current = KYCStatus.Refused;
			KYCStatus target = KYCStatus.Passed;

			// Act
			bool result = KycStatusRule.CanTransit(current, target);

			// Assert
			Assert.True(result);
		}

		[Fact]
		public void CanTransit_PassedToUnreviewed_ReturnsFalse()
		{
			// Arrange
			KYCStatus current = KYCStatus.Passed;
			KYCStatus target = KYCStatus.Unreviewed;

			// Act
			bool result = KycStatusRule.CanTransit(current, target);

			// Assert
			Assert.False(result);
		}

		[Fact]
		public void CanTransit_RefusedToUnreviewed_ReturnsFalse()
		{
			// Arrange
			KYCStatus current = KYCStatus.Refused;
			KYCStatus target = KYCStatus.Unreviewed;

			// Act
			bool result = KycStatusRule.CanTransit(current, target);

			// Assert
			Assert.False(result);
		}

		[Fact]
		public void CanTransit_UnreviewedToUnreviewed_ReturnsFalse()
		{
			// Arrange
			KYCStatus current = KYCStatus.Unreviewed;
			KYCStatus target = KYCStatus.Unreviewed;

			// Act
			bool result = KycStatusRule.CanTransit(current, target);

			// Assert
			Assert.False(result);
		}

		[Fact]
		public void CanTransit_PassedToPassed_ReturnsFalse()
		{
			// Arrange
			KYCStatus current = KYCStatus.Passed;
			KYCStatus target = KYCStatus.Passed;

			// Act
			bool result = KycStatusRule.CanTransit(current, target);

			// Assert
			Assert.False(result);
		}

		[Fact]
		public void CanTransit_RefusedToRefused_ReturnsFalse()
		{
			// Arrange
			KYCStatus current = KYCStatus.Refused;
			KYCStatus target = KYCStatus.Refused;

			// Act
			bool result = KycStatusRule.CanTransit(current, target);

			// Assert
			Assert.False(result);
		}

		[Fact]
		public void CanTransit_UndefinedCurrentToPassed_ReturnsFalse()
		{
			// Arrange
			KYCStatus current = (KYCStatus)999;
			KYCStatus target = KYCStatus.Passed;

			// Act
			bool result = KycStatusRule.CanTransit(current, target);

			// Assert
			Assert.False(result);
		}

		[Fact]
		public void CanTransit_PassedToUndefinedTarget_ReturnsFalse()
		{
			// Arrange
			KYCStatus current = KYCStatus.Passed;
			KYCStatus target = (KYCStatus)999;

			// Act
			bool result = KycStatusRule.CanTransit(current, target);

			// Assert
			Assert.False(result);
		}

		[Fact]
		public void CanTransit_SameUndefinedValues_ReturnsFalse()
		{
			// Arrange
			KYCStatus current = (KYCStatus)999;
			KYCStatus target = (KYCStatus)999;

			// Act
			bool result = KycStatusRule.CanTransit(current, target);

			// Assert
			Assert.False(result);
		}

		[Fact]
		public void CanTransit_DifferentUndefinedValues_ReturnsFalse()
		{
			// Arrange
			KYCStatus current = (KYCStatus)999;
			KYCStatus target = (KYCStatus)1000;

			// Act
			bool result = KycStatusRule.CanTransit(current, target);

			// Assert
			Assert.False(result);
		}
	}
}