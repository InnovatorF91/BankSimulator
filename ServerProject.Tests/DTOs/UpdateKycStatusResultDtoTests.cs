using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class UpdateKycStatusResultDtoTests
	{
		// UT-SV-DTOUPDATEKYCSTATUS-001
		[Fact]
		public void SuccessDto_NoArguments_ReturnsSuccessState()
		{
			// Act
			var dto = UpdateKycStatusResultDto.SuccessDto();

			// Assert
			Assert.IsType<UpdateKycStatusResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
		}

		// UT-SV-DTOUPDATEKYCSTATUS-002
		[Fact]
		public void Fail_InvalidCustomerData_ReturnsFailureState()
		{
			// Act
			var dto = UpdateKycStatusResultDto.Fail((int)CustomerErrorCode.InvalidCustomerData, "Invalid KYC status.");

			// Assert
			Assert.IsType<UpdateKycStatusResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1002, dto.Code);
			Assert.Equal("Invalid KYC status.", dto.Message);
		}

		// UT-SV-DTOUPDATEKYCSTATUS-003
		[Fact]
		public void Fail_KYCVerificationFailed_ReturnsFailureState()
		{
			// Act
			var dto = UpdateKycStatusResultDto.Fail((int)CustomerErrorCode.KYCVerificationFailed, "Cannot update KYC status because the customer's identity document information is incomplete.");

			// Assert
			Assert.IsType<UpdateKycStatusResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1004, dto.Code);
			Assert.Equal("Cannot update KYC status because the customer's identity document information is incomplete.", dto.Message);
		}

		// UT-SV-DTOUPDATEKYCSTATUS-004
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Act
			var s1 = UpdateKycStatusResultDto.SuccessDto();
			var f1 = UpdateKycStatusResultDto.Fail((int)CustomerErrorCode.InvalidCustomerData, "Invalid KYC status.");
			var s2 = UpdateKycStatusResultDto.SuccessDto();
			var f2 = UpdateKycStatusResultDto.Fail((int)CustomerErrorCode.KYCVerificationFailed, "Cannot update KYC status because the customer's identity document information is incomplete.");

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
			Assert.Equal(1002, f1.Code);
			Assert.Equal("Invalid KYC status.", f1.Message);
			Assert.False(f2.Success);
			Assert.Equal(1004, f2.Code);
			Assert.Equal("Cannot update KYC status because the customer's identity document information is incomplete.", f2.Message);
		}
	}
}