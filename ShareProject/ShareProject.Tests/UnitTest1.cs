//using Moq;
//using ShareProject.Common;

//namespace ShareProject.Tests
//{
//	public class UnitTest1
//	{
//		[Fact]
//		public void CanTransit_UnreviewedToPassed_ReturnsTrue()
//		{
//			// Arrange
//			KYCStatus current = KYCStatus.Unreviewed;
//			KYCStatus target = KYCStatus.Passed;

//			// Act
//			bool result = KycStatusRule.CanTransit(current, target);

//			// Assert
//			Assert.True(result);
//		}

//		[Fact]
//		public void Compare_ReturnsConfiguredValue()
//		{
//			// Arrange
//			var mock = new Mock<IComparer<int>>();

//			mock.Setup(x => x.Compare(1, 2))
//				.Returns(-1);

//			// Act
//			var actual = mock.Object.Compare(1, 2);

//			// Assert
//			Assert.Equal(-1, actual);

//			mock.Verify(x => x.Compare(1, 2), Times.Once());
//		}
//	}
//}