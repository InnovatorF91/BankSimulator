using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class BlockCardResultDtoTests
	{
		// UT-SV-DTOBLOCKCARD-001
		[Fact]
		public void SuccessDto_ValidCardIdAndStatus_ReturnsSuccessState()
		{
			// Act
			var dto = BlockCardResultDto.SuccessDto(4000000001L, CardStatus.Blocked);

			// Assert
			Assert.IsType<BlockCardResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.Equal(4000000001L, dto.CardId);
			Assert.Equal(CardStatus.Blocked, dto.Status);
		}

		// UT-SV-DTOBLOCKCARD-002
		[Fact]
		public void Fail_CardNotFoundOrAccessDenied_ReturnsFailureState()
		{
			// Act
			var dto = BlockCardResultDto.Fail((int)CardErrorCode.CardNotFoundOrAccessDenied, "The card does not exist or access is denied.");

			// Assert
			Assert.IsType<BlockCardResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(5001, dto.Code);
			Assert.Equal("The card does not exist or access is denied.", dto.Message);
			Assert.Equal(0L, dto.CardId);
			Assert.Equal(CardStatus.Active, dto.Status);
		}

		// UT-SV-DTOBLOCKCARD-003
		[Fact]
		public void Fail_UnableToOperateDb_ReturnsFailureState()
		{
			// Act
			var dto = BlockCardResultDto.Fail((int)CardErrorCode.UnableToOperateDb, "A database error occurred during the operation.");

			// Assert
			Assert.IsType<BlockCardResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(5099, dto.Code);
			Assert.Equal("A database error occurred during the operation.", dto.Message);
			Assert.Equal(0L, dto.CardId);
			Assert.Equal(CardStatus.Active, dto.Status);
		}

		// UT-SV-DTOBLOCKCARD-004
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Act
			var s1 = BlockCardResultDto.SuccessDto(4000000001L, CardStatus.Blocked);
			var f1 = BlockCardResultDto.Fail((int)CardErrorCode.CardNotFoundOrAccessDenied, "The card does not exist or access is denied.");
			var s2 = BlockCardResultDto.SuccessDto(4000000002L, CardStatus.Inactive);
			var f2 = BlockCardResultDto.Fail((int)CardErrorCode.UnableToOperateDb, "A database error occurred during the operation.");

			// Assert
			Assert.NotSame(s1, f1);
			Assert.NotSame(s1, s2);
			Assert.NotSame(s1, f2);
			Assert.NotSame(f1, s2);
			Assert.NotSame(f1, f2);
			Assert.NotSame(s2, f2);
			Assert.IsType<BlockCardResultDto>(s1);
			Assert.True(s1.Success);
			Assert.Equal(0, s1.Code);
			Assert.Null(s1.Message);
			Assert.Equal(4000000001L, s1.CardId);
			Assert.Equal(CardStatus.Blocked, s1.Status);
			Assert.IsType<BlockCardResultDto>(f1);
			Assert.False(f1.Success);
			Assert.Equal(5001, f1.Code);
			Assert.Equal("The card does not exist or access is denied.", f1.Message);
			Assert.Equal(0L, f1.CardId);
			Assert.Equal(CardStatus.Active, f1.Status);
			Assert.IsType<BlockCardResultDto>(s2);
			Assert.True(s2.Success);
			Assert.Equal(0, s2.Code);
			Assert.Null(s2.Message);
			Assert.Equal(4000000002L, s2.CardId);
			Assert.Equal(CardStatus.Inactive, s2.Status);
			Assert.IsType<BlockCardResultDto>(f2);
			Assert.False(f2.Success);
			Assert.Equal(5099, f2.Code);
			Assert.Equal("A database error occurred during the operation.", f2.Message);
			Assert.Equal(0L, f2.CardId);
			Assert.Equal(CardStatus.Active, f2.Status);
		}
	}
}