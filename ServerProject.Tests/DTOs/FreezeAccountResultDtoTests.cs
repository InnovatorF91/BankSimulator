using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class FreezeAccountResultDtoTests
	{
		// UT-SV-DTOFREEZEACCOUNT-001
		[Fact]
		public void SuccessDto_ValidAccountData_ReturnsSuccessState()
		{
			// Arrange
			var updateDateA = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc);

			// Act
			var dto = FreezeAccountResultDto.SuccessDto(
				4000000001L,
				AccountStatus.Frozen,
				updateDateA);

			// Assert
			Assert.IsType<FreezeAccountResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.Equal(4000000001L, dto.AccountId);
			Assert.Equal(AccountStatus.Frozen, dto.Status);
			Assert.Equal(updateDateA, dto.UpdateDate);
			Assert.Equal(DateTimeKind.Utc, dto.UpdateDate.Kind);
		}

		// UT-SV-DTOFREEZEACCOUNT-002
		[Fact]
		public void Failure_AccountAlreadyClosed_ReturnsFailureState()
		{
			// Act
			var dto = FreezeAccountResultDto.Failure((int)AccountErrorCode.AccountAlreadyClosed, "The account has already been closed.");

			// Assert
			Assert.IsType<FreezeAccountResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(2006, dto.Code);
			Assert.Equal("The account has already been closed.", dto.Message);
			Assert.Equal(0L, dto.AccountId);
			Assert.Equal((AccountStatus)0, dto.Status);
			Assert.Equal(DateTime.MinValue, dto.UpdateDate);
			Assert.Equal(DateTimeKind.Unspecified, dto.UpdateDate.Kind);
		}

		// UT-SV-DTOFREEZEACCOUNT-003
		[Fact]
		public void Failure_AccountStatusInvalid_ReturnsFailureState()
		{
			// Act
			var dto = FreezeAccountResultDto.Failure((int)AccountErrorCode.AccountStatusInvalid, "The account is already frozen.");

			// Assert
			Assert.IsType<FreezeAccountResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(2008, dto.Code);
			Assert.Equal("The account is already frozen.", dto.Message);
			Assert.Equal(0L, dto.AccountId);
			Assert.Equal((AccountStatus)0, dto.Status);
			Assert.Equal(DateTime.MinValue, dto.UpdateDate);
			Assert.Equal(DateTimeKind.Unspecified, dto.UpdateDate.Kind);
		}

		// UT-SV-DTOFREEZEACCOUNT-004
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Arrange
			var updateDateA = new DateTime(2026, 12, 10, 9, 15, 30, DateTimeKind.Utc);

			var updateDateB = new DateTime(2026, 12, 20, 9, 15, 30, DateTimeKind.Utc);

			// Act
			var s1 = FreezeAccountResultDto.SuccessDto(
				4000000001L,
				AccountStatus.Frozen,
				updateDateA);
			var f1 = FreezeAccountResultDto.Failure((int)AccountErrorCode.AccountAlreadyClosed, "The account has already been closed.");
			var s2 = FreezeAccountResultDto.SuccessDto(
				4000000002L,
				AccountStatus.Active,
				updateDateB);
			var f2 = FreezeAccountResultDto.Failure((int)AccountErrorCode.AccountStatusInvalid, "The account is already frozen.");

			// Assert
			Assert.NotSame(s1, f1);
			Assert.NotSame(s1, s2);
			Assert.NotSame(s1, f2);
			Assert.NotSame(f1, s2);
			Assert.NotSame(f1, f2);
			Assert.NotSame(s2, f2);
			Assert.IsType<FreezeAccountResultDto>(s1);
			Assert.True(s1.Success);
			Assert.Equal(0, s1.Code);
			Assert.Null(s1.Message);
			Assert.Equal(4000000001L, s1.AccountId);
			Assert.Equal(AccountStatus.Frozen, s1.Status);
			Assert.Equal(updateDateA, s1.UpdateDate);
			Assert.Equal(DateTimeKind.Utc, s1.UpdateDate.Kind);
			Assert.IsType<FreezeAccountResultDto>(f1);
			Assert.False(f1.Success);
			Assert.Equal(2006, f1.Code);
			Assert.Equal("The account has already been closed.", f1.Message);
			Assert.Equal(0L, f1.AccountId);
			Assert.Equal((AccountStatus)0, f1.Status);
			Assert.Equal(DateTime.MinValue, f1.UpdateDate);
			Assert.Equal(DateTimeKind.Unspecified, f1.UpdateDate.Kind);
			Assert.IsType<FreezeAccountResultDto>(s2);
			Assert.True(s2.Success);
			Assert.Equal(0, s2.Code);
			Assert.Null(s2.Message);
			Assert.Equal(4000000002L, s2.AccountId);
			Assert.Equal(AccountStatus.Active, s2.Status);
			Assert.Equal(updateDateB, s2.UpdateDate);
			Assert.Equal(DateTimeKind.Utc, s2.UpdateDate.Kind);
			Assert.IsType<FreezeAccountResultDto>(f2);
			Assert.False(f2.Success);
			Assert.Equal(2008, f2.Code);
			Assert.Equal("The account is already frozen.", f2.Message);
			Assert.Equal(0L, f2.AccountId);
			Assert.Equal((AccountStatus)0, f2.Status);
			Assert.Equal(DateTime.MinValue, f2.UpdateDate);
			Assert.Equal(DateTimeKind.Unspecified, f2.UpdateDate.Kind);
		}
	}
}