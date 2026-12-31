using ServerProject.Common;
using ShareProject.Common;

namespace ServerProject.Tests.Common.Exceptions
{
	public class CustomerOperationExceptionTests
	{
		// UT-SV-CUSTEX-001
		[Fact]
		public void Constructor_CustomerNotFound_PreservesErrorCodeAndMessage()
		{
			// Arrange
			var errorCode = CustomerErrorCode.CustomerNotFound;
			const string message = "Customer not found.";

			// Act
			var exception = new CustomerOperationException(errorCode, message);

			// Assert
			Assert.Equal(CustomerErrorCode.CustomerNotFound, exception.ErrorCode);
			Assert.Equal("Customer not found.", exception.Message);
			Assert.Null(exception.InnerException);
		}

		// UT-SV-CUSTEX-002
		[Fact]
		public void Constructor_DuplicateCustomer_PreservesErrorCodeAndMessage()
		{
			// Arrange
			var errorCode = CustomerErrorCode.DuplicateCustomer;
			const string message = "Duplicate customer.";

			// Act
			var exception = new CustomerOperationException(errorCode, message);

			// Assert
			Assert.Equal(CustomerErrorCode.DuplicateCustomer, exception.ErrorCode);
			Assert.Equal("Duplicate customer.", exception.Message);
			Assert.Null(exception.InnerException);
		}

		// UT-SV-CUSTEX-003
		[Fact]
		public void Constructor_InnerExceptionProvided_PreservesErrorCodeMessageAndInnerException()
		{
			// Arrange
			var errorCode = CustomerErrorCode.DuplicateCustomer;
			const string message = "Duplicate customer.";
			var innerException = new InvalidOperationException("Original database failure.");

			// Act
			var exception = new CustomerOperationException(errorCode, message, innerException);

			// Assert
			Assert.Equal(errorCode, exception.ErrorCode);
			Assert.Equal(message, exception.Message);
			Assert.Same(innerException, exception.InnerException);
		}
	}
}