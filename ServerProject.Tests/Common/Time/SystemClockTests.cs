using ServerProject.Common;

namespace ServerProject.Tests.Common.Time
{
	public class SystemClockTests
	{
		// UT-SV-SCLOCK-001
		[Fact]
		public void Now_NoArguments_ReturnsCurrentUtcDateTime()
		{
			// Arrange
			ITimeProvider clock = new SystemClock();

			// Act
			var before = DateTime.UtcNow;
			var result = clock.Now();
			var after = DateTime.UtcNow;

			// Assert
			Assert.InRange(result, before, after);
			Assert.Equal(DateTimeKind.Utc, result.Kind);
		}

		// UT-SV-SCLOCK-002
		[Fact]
		public void Today_NoArguments_ReturnsCurrentLocalDate()
		{
			// Arrange
			ITimeProvider clock = new SystemClock();

			// Act
			var before = DateTime.Today;
			var result = clock.Today();
			var after = DateTime.Today;

			// Assert
			Assert.Contains(result, new[] { before, after });
			Assert.Equal(TimeSpan.Zero, result.TimeOfDay);
			Assert.Equal(DateTimeKind.Local, result.Kind);
		}
	}
}