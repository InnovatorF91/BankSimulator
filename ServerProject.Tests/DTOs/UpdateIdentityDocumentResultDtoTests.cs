using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class UpdateIdentityDocumentResultDtoTests
	{
		// UT-SV-DTOUPDATEIDENTITYDOC-001
		[Fact]
		public void SuccessDto_NoArguments_ReturnsSuccessState()
		{
			// Act
			var dto = UpdateIdentityDocumentResultDto.SuccessDto();

			// Assert
			Assert.IsType<UpdateIdentityDocumentResultDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
		}

		// UT-SV-DTOUPDATEIDENTITYDOC-002
		[Fact]
		public void Fail_InvalidCustomerData_ReturnsFailureState()
		{
			// Act
			var dto = UpdateIdentityDocumentResultDto.Fail((int)CustomerErrorCode.InvalidCustomerData, "Invalid ID number format for the specified ID type.");

			// Assert
			Assert.IsType<UpdateIdentityDocumentResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1002, dto.Code);
			Assert.Equal("Invalid ID number format for the specified ID type.", dto.Message);
		}

		// UT-SV-DTOUPDATEIDENTITYDOC-003
		[Fact]
		public void Fail_CustomerNotFound_ReturnsFailureState()
		{
			// Act
			var dto = UpdateIdentityDocumentResultDto.Fail((int)CustomerErrorCode.CustomerNotFound, "Customer not found or already removed.");

			// Assert
			Assert.IsType<UpdateIdentityDocumentResultDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1001, dto.Code);
			Assert.Equal("Customer not found or already removed.", dto.Message);
		}

		// UT-SV-DTOUPDATEIDENTITYDOC-004
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Act
			var s1 = UpdateIdentityDocumentResultDto.SuccessDto();
			var f1 = UpdateIdentityDocumentResultDto.Fail((int)CustomerErrorCode.InvalidCustomerData, "Invalid ID number format for the specified ID type.");
			var s2 = UpdateIdentityDocumentResultDto.SuccessDto();
			var f2 = UpdateIdentityDocumentResultDto.Fail((int)CustomerErrorCode.CustomerNotFound, "Customer not found or already removed.");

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
			Assert.Equal("Invalid ID number format for the specified ID type.", f1.Message);
			Assert.False(f2.Success);
			Assert.Equal(1001, f2.Code);
			Assert.Equal("Customer not found or already removed.", f2.Message);
		}
	}
}