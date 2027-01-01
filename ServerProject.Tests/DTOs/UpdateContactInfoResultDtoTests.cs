using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class UpdateContactInfoResultDtoTests
	{
		// UT-SV-DTOUPDATECONTACTINFO-001
		[Fact]
		public void SuccessDto_NoArguments_ReturnsSuccessState()
		{
			// Act
			var dto = UpdateContactInfoResultDto.SuccessDto();

			// Assert
			Assert.IsType<UpdateContactInfoResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
		}

		// UT-SV-DTOUPDATECONTACTINFO-002
		[Fact]
		public void Fail_InvalidCustomerData_ReturnsFailureState()
		{
			// Act
			var dto = UpdateContactInfoResultDto.Fail((int)CustomerErrorCode.InvalidCustomerData, "Please enter at least one contact information (phone, email or address).");

			// Assert
			Assert.IsType<UpdateContactInfoResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1002, dto.Code);
			Assert.Equal("Please enter at least one contact information (phone, email or address).", dto.Message);
		}

		// UT-SV-DTOUPDATECONTACTINFO-003
		[Fact]
		public void Fail_DuplicateCustomer_ReturnsFailureState()
		{
			// Act
			var dto = UpdateContactInfoResultDto.Fail((int)CustomerErrorCode.DuplicateCustomer, "The phone number is already registered by another customer.");

			// Assert
			Assert.IsType<UpdateContactInfoResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1003, dto.Code);
			Assert.Equal("The phone number is already registered by another customer.", dto.Message);
		}

		// UT-SV-DTOUPDATECONTACTINFO-004
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Act
			var s1 = UpdateContactInfoResultDto.SuccessDto();
			var f1 = UpdateContactInfoResultDto.Fail((int)CustomerErrorCode.InvalidCustomerData, "Please enter at least one contact information (phone, email or address).");
			var s2 = UpdateContactInfoResultDto.SuccessDto();
			var f2 = UpdateContactInfoResultDto.Fail((int)CustomerErrorCode.DuplicateCustomer, "The phone number is already registered by another customer.");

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
			Assert.Equal("Please enter at least one contact information (phone, email or address).", f1.Message);
			Assert.False(f2.Success);
			Assert.Equal(1003, f2.Code);
			Assert.Equal("The phone number is already registered by another customer.", f2.Message);
		}
	}
}