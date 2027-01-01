using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class ForceCloseAccountResultDtoTests
	{
		// UT-SV-DTOFORCECLOSEACCOUNT-001
		[Fact]
		public void SuccessDto_ValidAccountData_ReturnsSuccessState()
		{
			// Arrange
			var closeDateA = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc);
			var updateDateA = new DateTime(2026, 12, 11, 10, 15, 30, DateTimeKind.Utc);

			// Act
			var dto = ForceCloseAccountResultDto.SuccessDto(
				4000000001L,
				AccountStatus.Closed,
				closeDateA,
				updateDateA);

			// Assert
			Assert.IsType<ForceCloseAccountResultDto>(dto);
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

		// UT-SV-DTOFORCECLOSEACCOUNT-002
		[Fact]
		public void Failure_AccountBalanceNotZero_ReturnsFailureState()
		{
			// Act
			var dto = ForceCloseAccountResultDto.Failure((int)AccountErrorCode.AccountBalanceNotZero, "The account balance is not zero.");

			// Assert
			Assert.IsType<ForceCloseAccountResultDto>(dto);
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

		// UT-SV-DTOFORCECLOSEACCOUNT-003
		[Fact]
		public void Failure_AccountStatusInvalid_ReturnsFailureState()
		{
			// Act
			var dto = ForceCloseAccountResultDto.Failure((int)AccountErrorCode.AccountStatusInvalid, "The account status is invalid for force closing.");

			// Assert
			Assert.IsType<ForceCloseAccountResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(2008, dto.Code);
			Assert.Equal("The account status is invalid for force closing.", dto.Message);
			Assert.Equal(0L, dto.AccountId);
			Assert.Equal((AccountStatus)0, dto.Status);
			Assert.Equal(DateTime.MinValue, dto.CloseDate);
			Assert.Equal(DateTimeKind.Unspecified, dto.CloseDate.Kind);
			Assert.Equal(DateTime.MinValue, dto.UpdateDate);
			Assert.Equal(DateTimeKind.Unspecified, dto.UpdateDate.Kind);
		}

		// UT-SV-DTOFORCECLOSEACCOUNT-004
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Arrange
			var closeDateA = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc);
			var updateDateA = new DateTime(2026, 12, 11, 10, 15, 30, DateTimeKind.Utc);

			var closeDateB = new DateTime(2026, 12, 20, 9, 15, 30, DateTimeKind.Utc);
			var updateDateB = new DateTime(2026, 12, 21, 10, 15, 30, DateTimeKind.Utc);

			// Act
			var s1 = ForceCloseAccountResultDto.SuccessDto(
				4000000001L,
				AccountStatus.Closed,
				closeDateA,
				updateDateA);
			var f1 = ForceCloseAccountResultDto.Failure((int)AccountErrorCode.AccountBalanceNotZero, "The account balance is not zero.");
			var s2 = ForceCloseAccountResultDto.SuccessDto(
				4000000002L,
				AccountStatus.Frozen,
				closeDateB,
				updateDateB);
			var f2 = ForceCloseAccountResultDto.Failure((int)AccountErrorCode.AccountStatusInvalid, "The account status is invalid for force closing.");

			// Assert
			Assert.NotSame(s1, f1);
			Assert.NotSame(s1, s2);
			Assert.NotSame(s1, f2);
			Assert.NotSame(f1, s2);
			Assert.NotSame(f1, f2);
			Assert.NotSame(s2, f2);
			Assert.IsType<ForceCloseAccountResultDto>(s1);
			Assert.True(s1.Success);
			Assert.Equal(0, s1.Code);
			Assert.Null(s1.Message);
			Assert.Equal(4000000001L, s1.AccountId);
			Assert.Equal(AccountStatus.Closed, s1.Status);
			Assert.Equal(closeDateA, s1.CloseDate);
			Assert.Equal(DateTimeKind.Utc, s1.CloseDate.Kind);
			Assert.Equal(updateDateA, s1.UpdateDate);
			Assert.Equal(DateTimeKind.Utc, s1.UpdateDate.Kind);
			Assert.IsType<ForceCloseAccountResultDto>(f1);
			Assert.False(f1.Success);
			Assert.Equal(2007, f1.Code);
			Assert.Equal("The account balance is not zero.", f1.Message);
			Assert.Equal(0L, f1.AccountId);
			Assert.Equal((AccountStatus)0, f1.Status);
			Assert.Equal(DateTime.MinValue, f1.CloseDate);
			Assert.Equal(DateTimeKind.Unspecified, f1.CloseDate.Kind);
			Assert.Equal(DateTime.MinValue, f1.UpdateDate);
			Assert.Equal(DateTimeKind.Unspecified, f1.UpdateDate.Kind);
			Assert.IsType<ForceCloseAccountResultDto>(s2);
			Assert.True(s2.Success);
			Assert.Equal(0, s2.Code);
			Assert.Null(s2.Message);
			Assert.Equal(4000000002L, s2.AccountId);
			Assert.Equal(AccountStatus.Frozen, s2.Status);
			Assert.Equal(closeDateB, s2.CloseDate);
			Assert.Equal(DateTimeKind.Utc, s2.CloseDate.Kind);
			Assert.Equal(updateDateB, s2.UpdateDate);
			Assert.Equal(DateTimeKind.Utc, s2.UpdateDate.Kind);
			Assert.IsType<ForceCloseAccountResultDto>(f2);
			Assert.False(f2.Success);
			Assert.Equal(2008, f2.Code);
			Assert.Equal("The account status is invalid for force closing.", f2.Message);
			Assert.Equal(0L, f2.AccountId);
			Assert.Equal((AccountStatus)0, f2.Status);
			Assert.Equal(DateTime.MinValue, f2.CloseDate);
			Assert.Equal(DateTimeKind.Unspecified, f2.CloseDate.Kind);
			Assert.Equal(DateTime.MinValue, f2.UpdateDate);
			Assert.Equal(DateTimeKind.Unspecified, f2.UpdateDate.Kind);
		}
	}
}