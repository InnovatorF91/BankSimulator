using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class RemoveCustomerResultDtoTests
	{
		// UT-SV-DTOREMOVECUSTOMER-001
		[Fact]
		public void SuccessDto_NoArguments_ReturnsSuccessState()
		{
			// Act
			var dto = RemoveCustomerResultDto.SuccessDto();

			// Assert
			Assert.IsType<RemoveCustomerResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
		}

		// UT-SV-DTOREMOVECUSTOMER-002
		[Fact]
		public void Fail_InvalidCustomerData_ReturnsFailureState()
		{
			// Act
			var dto = RemoveCustomerResultDto.Fail((int)CustomerErrorCode.InvalidCustomerData, "Customer ID must be a positive integer.");

			// Assert
			Assert.IsType<RemoveCustomerResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1002, dto.Code);
			Assert.Equal("Customer ID must be a positive integer.", dto.Message);
		}

		// UT-SV-DTOREMOVECUSTOMER-003
		[Fact]
		public void Fail_CustomerNotFound_ReturnsFailureState()
		{
			// Act
			var dto = RemoveCustomerResultDto.Fail((int)CustomerErrorCode.CustomerNotFound, "Customer not found or already removed.");

			// Assert
			Assert.IsType<RemoveCustomerResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1001, dto.Code);
			Assert.Equal("Customer not found or already removed.", dto.Message);
		}

		// UT-SV-DTOREMOVECUSTOMER-004
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Act
			var s1 = RemoveCustomerResultDto.SuccessDto();
			var f1 = RemoveCustomerResultDto.Fail((int)CustomerErrorCode.InvalidCustomerData, "Customer ID must be a positive integer.");
			var s2 = RemoveCustomerResultDto.SuccessDto();
			var f2 = RemoveCustomerResultDto.Fail((int)CustomerErrorCode.CustomerNotFound, "Customer not found or already removed.");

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
			Assert.Equal("Customer ID must be a positive integer.", f1.Message);
			Assert.False(f2.Success);
			Assert.Equal(1001, f2.Code);
			Assert.Equal("Customer not found or already removed.", f2.Message);
		}
	}
}