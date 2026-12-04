//using Moq;
//using ServerProject.Common;

//namespace ServerProject.Tests
//{
//	public class UnitTest1
//	{
//		[Fact]
//		public void Validate_ValidPassword_ReturnsSuccess()
//		{
//			// Arrange
//			var validator = new PasswordValidator();
//			string password = "Test1234";

//			// Act
//			var result = validator.Validate(password);

//			// Assert
//			Assert.True(result.IsValid);
//			Assert.Equal(string.Empty, result.Message);
//		}

//		[Fact]
//		public void Now_ReturnsConfiguredUtcTime()
//		{
//			// Arrange
//			var expected = new DateTime(
//				2026, 12, 4, 0, 0, 0,
//				DateTimeKind.Utc);

//			var mock = new Mock<ITimeProvider>();

//			mock.Setup(x => x.Now())
//				.Returns(expected);

//			// Act
//			var actual = mock.Object.Now();

//			// Assert
//			Assert.Equal(expected, actual);
//			Assert.Equal(DateTimeKind.Utc, actual.Kind);

//			mock.Verify(x => x.Now(), Times.Once());
//		}
//	}
//}