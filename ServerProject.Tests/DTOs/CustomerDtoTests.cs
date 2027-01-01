using ServerProject.DTOs;
using ShareProject.Common;

namespace ServerProject.Tests.DTOs
{
	public class CustomerDtoTests
	{
		// UT-SV-DTOCUSTOMER-001
		[Fact]
		public void SuccessDto_AllValues_ReturnsMappedSuccessState()
		{
			// Arrange
			var birthDate1 = new DateTime(1990, 3, 11, 0, 0, 0, DateTimeKind.Utc);
			var createdAt = new DateTime(2025, 3, 1, 9, 0, 0, DateTimeKind.Utc);
			var updatedAt = new DateTime(2026, 10, 1, 12, 0, 0, DateTimeKind.Utc);
			var deletedAt = new DateTime(2026, 12, 1, 16, 0, 0, DateTimeKind.Utc);

			// Act
			var dto = CustomerDto.SuccessDto(
				101,
				"Test Customer A",
				birthDate1,
				Gender.female,
				IDType.Passport,
				"TEST-PASSPORT-A",
				"Test Address A",
				"000-0000-0001",
				"customer-a@example.test",
				KYCStatus.Passed,
				createdAt,
				updatedAt,
				deletedAt,
				true,
				"Test removal reason");

			// Assert
			Assert.IsType<CustomerDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.Equal(101, dto.CustomerId);
			Assert.Equal("Test Customer A", dto.Name);
			Assert.Equal(birthDate1, dto.BirthDate);
			Assert.Equal(Gender.female, dto.Gender);
			Assert.Equal(IDType.Passport, dto.IDType);
			Assert.Equal("TEST-PASSPORT-A", dto.IDNumber);
			Assert.Equal("Test Address A", dto.Address);
			Assert.Equal("000-0000-0001", dto.Phone);
			Assert.Equal("customer-a@example.test", dto.Email);
			Assert.Equal(KYCStatus.Passed, dto.KYCStatus);
			Assert.Equal(createdAt, dto.CreatedAt);
			Assert.Equal(updatedAt, dto.UpdateAt);
			Assert.Equal(deletedAt, dto.DeletedAt);
			Assert.True(dto.IsDeleted);
			Assert.Equal("Test removal reason", dto.DeletedReason);
			Assert.Equal(DateTimeKind.Utc, dto.BirthDate.Kind);
			Assert.Equal(DateTimeKind.Utc, dto.CreatedAt?.Kind);
			Assert.Equal(DateTimeKind.Utc, dto.UpdateAt?.Kind);
			Assert.Equal(DateTimeKind.Utc, dto.DeletedAt?.Kind);
		}

		// UT-SV-DTOCUSTOMER-002
		[Fact]
		public void SuccessDto_OptionalArgumentsOmitted_ReturnsDefaultOptionalValues()
		{
			// Arrange
			var birthDate2 = new DateTime(1995, 6, 12, 0, 0, 0, DateTimeKind.Utc);

			// Act
			var dto = CustomerDto.SuccessDto(202, "Test Customer B", birthDate2);

			// Assert
			Assert.IsType<CustomerDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.Equal(202, dto.CustomerId);
			Assert.Equal("Test Customer B", dto.Name);
			Assert.Equal(birthDate2, dto.BirthDate);
			Assert.Null(dto.Gender);
			Assert.Null(dto.IDType);
			Assert.Null(dto.IDNumber);
			Assert.Null(dto.Address);
			Assert.Null(dto.Phone);
			Assert.Null(dto.Email);
			Assert.Null(dto.KYCStatus);
			Assert.Null(dto.CreatedAt);
			Assert.Null(dto.UpdateAt);
			Assert.Null(dto.DeletedAt);
			Assert.False(dto.IsDeleted);
			Assert.Null(dto.DeletedReason);
			Assert.Equal(DateTimeKind.Utc, dto.BirthDate.Kind);
		}

		// UT-SV-DTOCUSTOMER-003
		[Fact]
		public void SuccessDto_ExplicitNullAndEmptyValues_PreservesValues()
		{
			// Arrange
			var birthDate3 = new DateTime(1998, 7, 15, 0, 0, 0, DateTimeKind.Utc);

			// Act
			var dto = CustomerDto.SuccessDto(303, "Test Customer C", birthDate3,
				gender: Gender.male, idType: null, idNumber: string.Empty,
				address: null, phone: string.Empty, email: null,
				kycStatus: KYCStatus.Unreviewed, createdAt: null, updateAt: null,
				deletedAt: null, isDeleted: false, deletedReason: string.Empty);

			// Assert
			Assert.IsType<CustomerDto>(dto);
			Assert.True(dto.Success);
			Assert.Equal(0, dto.Code);
			Assert.Null(dto.Message);
			Assert.Equal(303, dto.CustomerId);
			Assert.Equal("Test Customer C", dto.Name);
			Assert.Equal(birthDate3, dto.BirthDate);
			Assert.Equal(Gender.male, dto.Gender);
			Assert.Null(dto.IDType);
			Assert.Equal(string.Empty, dto.IDNumber);
			Assert.Null(dto.Address);
			Assert.Equal(string.Empty, dto.Phone);
			Assert.Null(dto.Email);
			Assert.Equal(KYCStatus.Unreviewed, dto.KYCStatus);
			Assert.Null(dto.CreatedAt);
			Assert.Null(dto.UpdateAt);
			Assert.Null(dto.DeletedAt);
			Assert.False(dto.IsDeleted);
			Assert.Equal(string.Empty, dto.DeletedReason);
			Assert.Equal(DateTimeKind.Utc, dto.BirthDate.Kind);
		}

		// UT-SV-DTOCUSTOMER-004
		[Fact]
		public void Fail_InvalidCustomerData_ReturnsFailureState()
		{
			// Act
			var dto = CustomerDto.Fail((int)CustomerErrorCode.InvalidCustomerData, "Customer ID must be a positive integer.");

			// Assert
			Assert.IsType<CustomerDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1002, dto.Code);
			Assert.Equal("Customer ID must be a positive integer.", dto.Message);
			Assert.Equal(0, dto.CustomerId);
			Assert.Equal(string.Empty, dto.Name);
			Assert.Equal(default(DateTime), dto.BirthDate);
			Assert.Null(dto.Gender);
			Assert.Null(dto.IDType);
			Assert.Equal(string.Empty, dto.IDNumber);
			Assert.Equal(string.Empty, dto.Address);
			Assert.Equal(string.Empty, dto.Phone);
			Assert.Equal(string.Empty, dto.Email);
			Assert.Null(dto.KYCStatus);
			Assert.Null(dto.CreatedAt);
			Assert.Null(dto.UpdateAt);
			Assert.Null(dto.DeletedAt);
			Assert.False(dto.IsDeleted);
			Assert.Equal(string.Empty, dto.DeletedReason);
		}

		// UT-SV-DTOCUSTOMER-005
		[Fact]
		public void Fail_CustomerNotFound_ReturnsFailureState()
		{
			// Act
			var dto = CustomerDto.Fail((int)CustomerErrorCode.CustomerNotFound, "Invalid Customer ID.");

			// Assert
			Assert.IsType<CustomerDto>(dto);
			Assert.False(dto.Success);
			Assert.Equal(1001, dto.Code);
			Assert.Equal("Invalid Customer ID.", dto.Message);
			Assert.Equal(0, dto.CustomerId);
			Assert.Equal(string.Empty, dto.Name);
			Assert.Equal(default(DateTime), dto.BirthDate);
			Assert.Null(dto.Gender);
			Assert.Null(dto.IDType);
			Assert.Equal(string.Empty, dto.IDNumber);
			Assert.Equal(string.Empty, dto.Address);
			Assert.Equal(string.Empty, dto.Phone);
			Assert.Equal(string.Empty, dto.Email);
			Assert.Null(dto.KYCStatus);
			Assert.Null(dto.CreatedAt);
			Assert.Null(dto.UpdateAt);
			Assert.Null(dto.DeletedAt);
			Assert.False(dto.IsDeleted);
			Assert.Equal(string.Empty, dto.DeletedReason);
		}

		// UT-SV-DTOCUSTOMER-006
		[Fact]
		public void Factories_MultipleCalls_ReturnIndependentResults()
		{
			// Arrange
			var birthDate1 = new DateTime(1990, 3, 11, 0, 0, 0, DateTimeKind.Utc);
			var createdAt = new DateTime(2025, 3, 1, 9, 0, 0, DateTimeKind.Utc);
			var updatedAt = new DateTime(2026, 10, 1, 12, 0, 0, DateTimeKind.Utc);
			var deletedAt = new DateTime(2026, 12, 1, 16, 0, 0, DateTimeKind.Utc);
			var birthDate2 = new DateTime(1995, 6, 12, 0, 0, 0, DateTimeKind.Utc);

			// Act
			var s1 = CustomerDto.SuccessDto(
				101,
				"Test Customer A",
				birthDate1,
				Gender.female,
				IDType.Passport,
				"TEST-PASSPORT-A",
				"Test Address A",
				"000-0000-0001",
				"customer-a@example.test",
				KYCStatus.Passed,
				createdAt,
				updatedAt,
				deletedAt,
				true,
				"Test removal reason");
			var f1 = CustomerDto.Fail((int)CustomerErrorCode.InvalidCustomerData, "Customer ID must be a positive integer.");
			var s2 = CustomerDto.SuccessDto(202, "Test Customer B", birthDate2);
			var f2 = CustomerDto.Fail((int)CustomerErrorCode.CustomerNotFound, "Invalid Customer ID.");

			// Assert
			Assert.NotSame(s1, f1);
			Assert.NotSame(s1, s2);
			Assert.NotSame(s1, f2);
			Assert.NotSame(f1, s2);
			Assert.NotSame(f1, f2);
			Assert.NotSame(s2, f2);
			Assert.IsType<CustomerDto>(s1);
			Assert.True(s1.Success);
			Assert.Equal(0, s1.Code);
			Assert.Null(s1.Message);
			Assert.Equal(101, s1.CustomerId);
			Assert.Equal("Test Customer A", s1.Name);
			Assert.Equal(birthDate1, s1.BirthDate);
			Assert.Equal(Gender.female, s1.Gender);
			Assert.Equal(IDType.Passport, s1.IDType);
			Assert.Equal("TEST-PASSPORT-A", s1.IDNumber);
			Assert.Equal("Test Address A", s1.Address);
			Assert.Equal("000-0000-0001", s1.Phone);
			Assert.Equal("customer-a@example.test", s1.Email);
			Assert.Equal(KYCStatus.Passed, s1.KYCStatus);
			Assert.Equal(createdAt, s1.CreatedAt);
			Assert.Equal(updatedAt, s1.UpdateAt);
			Assert.Equal(deletedAt, s1.DeletedAt);
			Assert.True(s1.IsDeleted);
			Assert.Equal("Test removal reason", s1.DeletedReason);
			Assert.Equal(DateTimeKind.Utc, s1.BirthDate.Kind);
			Assert.Equal(DateTimeKind.Utc, s1.CreatedAt?.Kind);
			Assert.Equal(DateTimeKind.Utc, s1.UpdateAt?.Kind);
			Assert.Equal(DateTimeKind.Utc, s1.DeletedAt?.Kind);
			Assert.IsType<CustomerDto>(f1);
			Assert.False(f1.Success);
			Assert.Equal(1002, f1.Code);
			Assert.Equal("Customer ID must be a positive integer.", f1.Message);
			Assert.Equal(0, f1.CustomerId);
			Assert.Equal(string.Empty, f1.Name);
			Assert.Equal(default(DateTime), f1.BirthDate);
			Assert.Null(f1.Gender);
			Assert.Null(f1.IDType);
			Assert.Equal(string.Empty, f1.IDNumber);
			Assert.Equal(string.Empty, f1.Address);
			Assert.Equal(string.Empty, f1.Phone);
			Assert.Equal(string.Empty, f1.Email);
			Assert.Null(f1.KYCStatus);
			Assert.Null(f1.CreatedAt);
			Assert.Null(f1.UpdateAt);
			Assert.Null(f1.DeletedAt);
			Assert.False(f1.IsDeleted);
			Assert.Equal(string.Empty, f1.DeletedReason);
			Assert.IsType<CustomerDto>(s2);
			Assert.True(s2.Success);
			Assert.Equal(0, s2.Code);
			Assert.Null(s2.Message);
			Assert.Equal(202, s2.CustomerId);
			Assert.Equal("Test Customer B", s2.Name);
			Assert.Equal(birthDate2, s2.BirthDate);
			Assert.Null(s2.Gender);
			Assert.Null(s2.IDType);
			Assert.Null(s2.IDNumber);
			Assert.Null(s2.Address);
			Assert.Null(s2.Phone);
			Assert.Null(s2.Email);
			Assert.Null(s2.KYCStatus);
			Assert.Null(s2.CreatedAt);
			Assert.Null(s2.UpdateAt);
			Assert.Null(s2.DeletedAt);
			Assert.False(s2.IsDeleted);
			Assert.Null(s2.DeletedReason);
			Assert.Equal(DateTimeKind.Utc, s2.BirthDate.Kind);
			Assert.IsType<CustomerDto>(f2);
			Assert.False(f2.Success);
			Assert.Equal(1001, f2.Code);
			Assert.Equal("Invalid Customer ID.", f2.Message);
			Assert.Equal(0, f2.CustomerId);
			Assert.Equal(string.Empty, f2.Name);
			Assert.Equal(default(DateTime), f2.BirthDate);
			Assert.Null(f2.Gender);
			Assert.Null(f2.IDType);
			Assert.Equal(string.Empty, f2.IDNumber);
			Assert.Equal(string.Empty, f2.Address);
			Assert.Equal(string.Empty, f2.Phone);
			Assert.Equal(string.Empty, f2.Email);
			Assert.Null(f2.KYCStatus);
			Assert.Null(f2.CreatedAt);
			Assert.Null(f2.UpdateAt);
			Assert.Null(f2.DeletedAt);
			Assert.False(f2.IsDeleted);
			Assert.Equal(string.Empty, f2.DeletedReason);
		}
	}
}