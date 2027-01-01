using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class ChangeCardPinResultDtoTests
	{
		// UT-SV-DTOCHANGECARDPIN-001
		[Fact]
		public void SuccessDto_ValidCardId_ReturnsSuccessState()
		{
			// Act
			var dto = ChangeCardPinResultDto.SuccessDto(4000000001L);

			// Assert
			Assert.IsType<ChangeCardPinResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.Equal(4000000001L, dto.CardId);
		}

		// UT-SV-DTOCHANGECARDPIN-002
		[Fact]
		public void Failure_CurrentPINIncorrect_ReturnsFailureState()
		{
			// Act
			var dto = ChangeCardPinResultDto.Failure((int)CardErrorCode.CurrentPINIncorrect, "The current PIN is incorrect.");

			// Assert
			Assert.IsType<ChangeCardPinResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(5020, dto.Code);
			Assert.Equal("The current PIN is incorrect.", dto.Message);
			Assert.Equal(0L, dto.CardId);
		}

		// UT-SV-DTOCHANGECARDPIN-003
		[Fact]
		public void Failure_PINLocked_ReturnsFailureState()
		{
			// Act
			var dto = ChangeCardPinResultDto.Failure((int)CardErrorCode.PINLocked, "PIN verification is temporarily locked.");

			// Assert
			Assert.IsType<ChangeCardPinResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(5021, dto.Code);
			Assert.Equal("PIN verification is temporarily locked.", dto.Message);
			Assert.Equal(0L, dto.CardId);
		}

		// UT-SV-DTOCHANGECARDPIN-004
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Act
			var s1 = ChangeCardPinResultDto.SuccessDto(4000000001L);
			var f1 = ChangeCardPinResultDto.Failure((int)CardErrorCode.CurrentPINIncorrect, "The current PIN is incorrect.");
			var s2 = ChangeCardPinResultDto.SuccessDto(4000000002L);
			var f2 = ChangeCardPinResultDto.Failure((int)CardErrorCode.PINLocked, "PIN verification is temporarily locked.");

			// Assert
			Assert.NotSame(s1, f1);
			Assert.NotSame(s1, s2);
			Assert.NotSame(s1, f2);
			Assert.NotSame(f1, s2);
			Assert.NotSame(f1, f2);
			Assert.NotSame(s2, f2);
			Assert.IsType<ChangeCardPinResultDto>(s1);
			Assert.True(s1.Success);
			Assert.Equal(0, s1.Code);
			Assert.Null(s1.Message);
			Assert.Equal(4000000001L, s1.CardId);
			Assert.IsType<ChangeCardPinResultDto>(f1);
			Assert.False(f1.Success);
			Assert.Equal(5020, f1.Code);
			Assert.Equal("The current PIN is incorrect.", f1.Message);
			Assert.Equal(0L, f1.CardId);
			Assert.IsType<ChangeCardPinResultDto>(s2);
			Assert.True(s2.Success);
			Assert.Equal(0, s2.Code);
			Assert.Null(s2.Message);
			Assert.Equal(4000000002L, s2.CardId);
			Assert.IsType<ChangeCardPinResultDto>(f2);
			Assert.False(f2.Success);
			Assert.Equal(5021, f2.Code);
			Assert.Equal("PIN verification is temporarily locked.", f2.Message);
			Assert.Equal(0L, f2.CardId);
		}
	}
}