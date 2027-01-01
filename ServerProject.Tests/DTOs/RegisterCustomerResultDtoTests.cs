using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class RegisterCustomerResultDtoTests
	{
		// UT-SV-DTOREGISTERCUSTOMER-001
		[Fact]
		public void SuccessDto_ValidCustomerId_ReturnsSuccessState()
		{
			// Act
			var dto = RegisterCustomerResultDto.SuccessDto(101);

			// Assert
			Assert.IsType<RegisterCustomerResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.Equal(101, dto.CustomerId);
		}

		// UT-SV-DTOREGISTERCUSTOMER-002
		[Fact]
		public void Fail_InvalidCustomerData_ReturnsFailureState()
		{
			// Act
			var dto = RegisterCustomerResultDto.Fail((int)CustomerErrorCode.InvalidCustomerData, "Please enter the customer name.");

			// Assert
			Assert.IsType<RegisterCustomerResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1002, dto.Code);
			Assert.Equal("Please enter the customer name.", dto.Message);
			Assert.Equal(0, dto.CustomerId);
		}

		// UT-SV-DTOREGISTERCUSTOMER-003
		[Fact]
		public void Fail_DuplicateCustomer_ReturnsFailureState()
		{
			// Act
			var dto = RegisterCustomerResultDto.Fail((int)CustomerErrorCode.DuplicateCustomer, "The email address is already registered.");

			// Assert
			Assert.IsType<RegisterCustomerResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1003, dto.Code);
			Assert.Equal("The email address is already registered.", dto.Message);
			Assert.Equal(0, dto.CustomerId);
		}

		// UT-SV-DTOREGISTERCUSTOMER-004
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Act
			var s1 = RegisterCustomerResultDto.SuccessDto(101);
			var f1 = RegisterCustomerResultDto.Fail((int)CustomerErrorCode.InvalidCustomerData, "Please enter the customer name.");
			var s2 = RegisterCustomerResultDto.SuccessDto(202);
			var f2 = RegisterCustomerResultDto.Fail((int)CustomerErrorCode.DuplicateCustomer, "The email address is already registered.");

			// Assert
			Assert.NotSame(s1, f1);
			Assert.NotSame(s1, s2);
			Assert.NotSame(s1, f2);
			Assert.NotSame(f1, s2);
			Assert.NotSame(f1, f2);
			Assert.NotSame(s2, f2);
			Assert.IsType<RegisterCustomerResultDto>(s1);
			Assert.True(s1.Success);
			Assert.Equal(0, s1.Code);
			Assert.Null(s1.Message);
			Assert.Equal(101, s1.CustomerId);
			Assert.IsType<RegisterCustomerResultDto>(f1);
			Assert.False(f1.Success);
			Assert.Equal(1002, f1.Code);
			Assert.Equal("Please enter the customer name.", f1.Message);
			Assert.Equal(0, f1.CustomerId);
			Assert.IsType<RegisterCustomerResultDto>(s2);
			Assert.True(s2.Success);
			Assert.Equal(0, s2.Code);
			Assert.Null(s2.Message);
			Assert.Equal(202, s2.CustomerId);
			Assert.IsType<RegisterCustomerResultDto>(f2);
			Assert.False(f2.Success);
			Assert.Equal(1003, f2.Code);
			Assert.Equal("The email address is already registered.", f2.Message);
			Assert.Equal(0, f2.CustomerId);
		}
	}
}