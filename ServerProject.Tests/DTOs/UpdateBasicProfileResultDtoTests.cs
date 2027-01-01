using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class UpdateBasicProfileResultDtoTests
	{
		// UT-SV-DTOUPDATEBASICPROFILE-001
		[Fact]
		public void SuccessDto_NoArguments_ReturnsSuccessState()
		{
			// Act
			var dto = UpdateBasicProfileResultDto.SuccessDto();

			// Assert
			Assert.IsType<UpdateBasicProfileResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
		}

		// UT-SV-DTOUPDATEBASICPROFILE-002
		[Fact]
		public void Fail_InvalidCustomerData_ReturnsFailureState()
		{
			// Act
			var dto = UpdateBasicProfileResultDto.Fail((int)CustomerErrorCode.InvalidCustomerData, "Please enter the customer name.");

			// Assert
			Assert.IsType<UpdateBasicProfileResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1002, dto.Code);
			Assert.Equal("Please enter the customer name.", dto.Message);
		}

		// UT-SV-DTOUPDATEBASICPROFILE-003
		[Fact]
		public void Fail_CustomerNotFound_ReturnsFailureState()
		{
			// Act
			var dto = UpdateBasicProfileResultDto.Fail((int)CustomerErrorCode.CustomerNotFound, "Customer not found or already removed.");

			// Assert
			Assert.IsType<UpdateBasicProfileResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1001, dto.Code);
			Assert.Equal("Customer not found or already removed.", dto.Message);
		}

		// UT-SV-DTOUPDATEBASICPROFILE-004
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Act
			var s1 = UpdateBasicProfileResultDto.SuccessDto();
			var f1 = UpdateBasicProfileResultDto.Fail((int)CustomerErrorCode.InvalidCustomerData, "Please enter the customer name.");
			var s2 = UpdateBasicProfileResultDto.SuccessDto();
			var f2 = UpdateBasicProfileResultDto.Fail((int)CustomerErrorCode.CustomerNotFound, "Customer not found or already removed.");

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
			Assert.Equal("Please enter the customer name.", f1.Message);
			Assert.False(f2.Success);
			Assert.Equal(1001, f2.Code);
			Assert.Equal("Customer not found or already removed.", f2.Message);
		}
	}
}