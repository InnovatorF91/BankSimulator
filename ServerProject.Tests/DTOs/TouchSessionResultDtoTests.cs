using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class TouchSessionResultDtoTests
	{
		// UT-SV-DTOTOUCHSESSION-001
		[Fact]
		public void SuccessDto_NoArguments_ReturnsSuccessState()
		{
			// Act
			var dto = TouchSessionResultDto.SuccessDto();

			// Assert
			Assert.IsType<TouchSessionResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
		}

		// UT-SV-DTOTOUCHSESSION-002
		[Fact]
		public void Fail_SessionTouchRejected_ReturnsFailureState()
		{
			// Act
			var dto = TouchSessionResultDto.Fail((int)AuthErrorCode.SessionTouchRejected, "Failed to touch session.");

			// Assert
			Assert.IsType<TouchSessionResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1310, dto.Code);
			Assert.Equal("Failed to touch session.", dto.Message);
		}

		// UT-SV-DTOTOUCHSESSION-003
		[Fact]
		public void Fail_UnableToOperateDb_ReturnsFailureState()
		{
			// Act
			var dto = TouchSessionResultDto.Fail((int)AuthErrorCode.UnableToOperateDb, "Failed to touch session due to a database error.");

			// Assert
			Assert.IsType<TouchSessionResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1999, dto.Code);
			Assert.Equal("Failed to touch session due to a database error.", dto.Message);
		}

		// UT-SV-DTOTOUCHSESSION-004
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Act
			var s1 = TouchSessionResultDto.SuccessDto();
			var f1 = TouchSessionResultDto.Fail((int)AuthErrorCode.SessionTouchRejected, "Failed to touch session.");
			var s2 = TouchSessionResultDto.SuccessDto();
			var f2 = TouchSessionResultDto.Fail((int)AuthErrorCode.UnableToOperateDb, "Failed to touch session due to a database error.");

			// Assert
			Assert.NotSame(s1, s2);
			Assert.NotSame(f1, f2);
			Assert.NotSame(s1, f1);
			Assert.NotSame(s1, f2);
			Assert.NotSame(s2, f1);
			Assert.NotSame(s2, f2);
			Assert.True(s1.Success);
			Assert.Equal(0, s1.Code);
			Assert.Null(s1.Message);
			Assert.True(s2.Success);
			Assert.Equal(0, s2.Code);
			Assert.Null(s2.Message);
			Assert.False(f1.Success);
			Assert.Equal(1310, f1.Code);
			Assert.Equal("Failed to touch session.", f1.Message);
			Assert.False(f2.Success);
			Assert.Equal(1999, f2.Code);
			Assert.Equal("Failed to touch session due to a database error.", f2.Message);
		}
	}
}