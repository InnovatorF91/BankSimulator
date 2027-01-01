using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class CloseMyAccountResultDtoTests
	{
		// UT-SV-DTOCLOSEMYACCOUNT-001
		[Fact]
		public void SuccessDto_ValidAccountData_ReturnsSuccessState()
		{
			// Arrange
			var closeDateA = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc);
			var updateDateA = new DateTime(2026, 12, 11, 10, 15, 30, DateTimeKind.Utc);

			// Act
			var dto = CloseMyAccountResultDto.SuccessDto(
				4000000001L,
				AccountStatus.Closed,
				closeDateA,
				updateDateA);

			// Assert
			Assert.IsType<CloseMyAccountResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.Equal(4000000001L, dto.AccountId);
			Assert.Equal(AccountStatus.Closed, dto.Status);
			Assert.Equal(closeDateA, dto.CloseDate);
			Assert.Equal(DateTimeKind.Utc, dto.CloseDate.Kind);
			Assert.Equal(updateDateA, dto.UpdateDate);
			Assert.Equal(DateTimeKind.Utc, dto.UpdateDate.Kind);
		}

		// UT-SV-DTOCLOSEMYACCOUNT-002
		[Fact]
		public void Failure_AccountBalanceNotZero_ReturnsFailureState()
		{
			// Act
			var dto = CloseMyAccountResultDto.Failure((int)AccountErrorCode.AccountBalanceNotZero, "The account balance is not zero.");

			// Assert
			Assert.IsType<CloseMyAccountResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(2007, dto.Code);
			Assert.Equal("The account balance is not zero.", dto.Message);
			Assert.Equal(0L, dto.AccountId);
			Assert.Equal((AccountStatus)0, dto.Status);
			Assert.Equal(DateTime.MinValue, dto.CloseDate);
			Assert.Equal(DateTimeKind.Unspecified, dto.CloseDate.Kind);
			Assert.Equal(DateTime.MinValue, dto.UpdateDate);
			Assert.Equal(DateTimeKind.Unspecified, dto.UpdateDate.Kind);
		}

		// UT-SV-DTOCLOSEMYACCOUNT-003
		[Fact]
		public void Failure_AccountAlreadyClosed_ReturnsFailureState()
		{
			// Act
			var dto = CloseMyAccountResultDto.Failure((int)AccountErrorCode.AccountAlreadyClosed, "The account has already been closed.");

			// Assert
			Assert.IsType<CloseMyAccountResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(2006, dto.Code);
			Assert.Equal("The account has already been closed.", dto.Message);
			Assert.Equal(0L, dto.AccountId);
			Assert.Equal((AccountStatus)0, dto.Status);
			Assert.Equal(DateTime.MinValue, dto.CloseDate);
			Assert.Equal(DateTimeKind.Unspecified, dto.CloseDate.Kind);
			Assert.Equal(DateTime.MinValue, dto.UpdateDate);
			Assert.Equal(DateTimeKind.Unspecified, dto.UpdateDate.Kind);
		}

		// UT-SV-DTOCLOSEMYACCOUNT-004
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Arrange
			var closeDateA = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc);
			var updateDateA = new DateTime(2026, 12, 11, 10, 15, 30, DateTimeKind.Utc);

			var closeDateB = new DateTime(2026, 12, 20, 9, 15, 30, DateTimeKind.Utc);
			var updateDateB = new DateTime(2026, 12, 21, 10, 15, 30, DateTimeKind.Utc);

			// Act
			var s1 = CloseMyAccountResultDto.SuccessDto(
				4000000001L,
				AccountStatus.Closed,
				closeDateA,
				updateDateA);
			var f1 = CloseMyAccountResultDto.Failure((int)AccountErrorCode.AccountBalanceNotZero, "The account balance is not zero.");
			var s2 = CloseMyAccountResultDto.SuccessDto(
				4000000002L,
				AccountStatus.Frozen,
				closeDateB,
				updateDateB);
			var f2 = CloseMyAccountResultDto.Failure((int)AccountErrorCode.AccountAlreadyClosed, "The account has already been closed.");

			// Assert
			Assert.NotSame(s1, f1);
			Assert.NotSame(s1, s2);
			Assert.NotSame(s1, f2);
			Assert.NotSame(f1, s2);
			Assert.NotSame(f1, f2);
			Assert.NotSame(s2, f2);
			Assert.IsType<CloseMyAccountResultDto>(s1);
			Assert.True(s1.Success);
			Assert.Equal(0, s1.Code);
			Assert.Null(s1.Message);
			Assert.Equal(4000000001L, s1.AccountId);
			Assert.Equal(AccountStatus.Closed, s1.Status);
			Assert.Equal(closeDateA, s1.CloseDate);
			Assert.Equal(DateTimeKind.Utc, s1.CloseDate.Kind);
			Assert.Equal(updateDateA, s1.UpdateDate);
			Assert.Equal(DateTimeKind.Utc, s1.UpdateDate.Kind);
			Assert.IsType<CloseMyAccountResultDto>(f1);
			Assert.False(f1.Success);
			Assert.Equal(2007, f1.Code);
			Assert.Equal("The account balance is not zero.", f1.Message);
			Assert.Equal(0L, f1.AccountId);
			Assert.Equal((AccountStatus)0, f1.Status);
			Assert.Equal(DateTime.MinValue, f1.CloseDate);
			Assert.Equal(DateTimeKind.Unspecified, f1.CloseDate.Kind);
			Assert.Equal(DateTime.MinValue, f1.UpdateDate);
			Assert.Equal(DateTimeKind.Unspecified, f1.UpdateDate.Kind);
			Assert.IsType<CloseMyAccountResultDto>(s2);
			Assert.True(s2.Success);
			Assert.Equal(0, s2.Code);
			Assert.Null(s2.Message);
			Assert.Equal(4000000002L, s2.AccountId);
			Assert.Equal(AccountStatus.Frozen, s2.Status);
			Assert.Equal(closeDateB, s2.CloseDate);
			Assert.Equal(DateTimeKind.Utc, s2.CloseDate.Kind);
			Assert.Equal(updateDateB, s2.UpdateDate);
			Assert.Equal(DateTimeKind.Utc, s2.UpdateDate.Kind);
			Assert.IsType<CloseMyAccountResultDto>(f2);
			Assert.False(f2.Success);
			Assert.Equal(2006, f2.Code);
			Assert.Equal("The account has already been closed.", f2.Message);
			Assert.Equal(0L, f2.AccountId);
			Assert.Equal((AccountStatus)0, f2.Status);
			Assert.Equal(DateTime.MinValue, f2.CloseDate);
			Assert.Equal(DateTimeKind.Unspecified, f2.CloseDate.Kind);
			Assert.Equal(DateTime.MinValue, f2.UpdateDate);
			Assert.Equal(DateTimeKind.Unspecified, f2.UpdateDate.Kind);
		}
	}
}