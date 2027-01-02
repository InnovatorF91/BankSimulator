using System.Data;
using System.Data.Common;
using Microsoft.Extensions.Logging;
using Moq;
using ServerProject.Common;
using ServerProject.Entities;
using ServerProject.Repositories;
using ServerProject.Tests.Repositories.TestSupport;
using ShareProject.Common;

namespace ServerProject.Tests.Repositories
{
	public class CustomerRepositoryTests
	{
		private static readonly DateTime D1 = new(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc);
		private static readonly DateTime D2 = new(2026, 12, 2, 9, 0, 0, DateTimeKind.Utc);
		private static readonly DateTime D3 = new(2026, 12, 3, 9, 0, 0, DateTimeKind.Utc);
		private static readonly DateTime B1 = new(1990, 1, 15, 0, 0, 0, DateTimeKind.Unspecified);
		private static readonly DateOnly B2 = new(2000, 2, 29);
		private static readonly DateTime B3 = new(1995, 3, 11, 0, 0, 0, DateTimeKind.Unspecified);
		private static readonly DateTime ExpectedB2 = new(2000, 2, 29, 0, 0, 0, DateTimeKind.Unspecified);

		#region テストケース

		// UT-SV-CUSTREPO-001
		[Fact]
		public async Task GetCustomerById_SingleRow_ReturnsMappedEntity()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var expected = CreateC1();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCustomerById(1001);

			// Assert
			AssertMappedEntity(expected, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerById), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("Id", 1001));
		}

		// UT-SV-CUSTREPO-002
		[Fact]
		public async Task GetCustomerById_NoRows_ReturnsNull()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false);
			using var table = CreateTable();
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCustomerById(1001);

			// Assert
			Assert.Null(actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerById), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("Id", 1001));
		}

		// UT-SV-CUSTREPO-003
		[Fact]
		public async Task GetCustomerById_MultipleRows_ThrowsInvalidOperationException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var expected = CreateC1();
			using var table = CreateTable(expected, expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await Assert.ThrowsAsync<InvalidOperationException>(
				() => scope.Sut.GetCustomerById(1001));

			// Assert
			Assert.IsType<InvalidOperationException>(actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerById), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("Id", 1001));
		}

		// UT-SV-CUSTREPO-004
		[Fact]
		public async Task GetCustomerById_DatabaseThrows_PropagatesOriginalException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Reader, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.GetCustomerById(1001));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerById), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("Id", 1001));
		}

		// UT-SV-CUSTREPO-005
		[Fact]
		public async Task GetCustomerById_StartLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.Start);
			var expected = CreateC2();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCustomerById(1002);

			// Assert
			AssertMappedEntity(expected, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerById), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("Id", 1002));
		}

		// UT-SV-CUSTREPO-006
		[Fact]
		public async Task GetCustomerById_EndLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var expected = CreateC1();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCustomerById(1001);

			// Assert
			AssertMappedEntity(expected, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerById), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("Id", 1001));
		}

		// UT-SV-CUSTREPO-007
		[Fact]
		public async Task GetCustomerById_EndLogThrows_PreservesOriginalDatabaseException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Reader, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.GetCustomerById(1001));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerById), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("Id", 1001));
		}

		// UT-SV-CUSTREPO-008
		[Fact]
		public async Task InsertCustomer_PositiveId_ReturnsIdAndLogsCompleted()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var customer = CreateI1();
			var expectedInput = CreateI1();
			scope.Connection.EnqueueScalar(2001);

			// Act
			var actual = await scope.Sut.InsertCustomer(customer);

			// Assert
			Assert.Equal(2001, actual);
			AssertEntity(expectedInput, customer);
			scope.AssertExecution(
				nameof(CustomerRepository.InsertCustomer), FakeDbOperation.Scalar,
				LogOutcome.Completed,
				InsertParameters(expectedInput));
		}

		// UT-SV-CUSTREPO-009
		[Fact]
		public async Task InsertCustomer_NullableFields_ReturnsIdAndLogsCompleted()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false);
			var customer = CreateI2();
			var expectedInput = CreateI2();
			scope.Connection.EnqueueScalar(2002);

			// Act
			var actual = await scope.Sut.InsertCustomer(customer);

			// Assert
			Assert.Equal(2002, actual);
			AssertEntity(expectedInput, customer);
			scope.AssertExecution(
				nameof(CustomerRepository.InsertCustomer), FakeDbOperation.Scalar,
				LogOutcome.Completed,
				InsertParameters(expectedInput));
		}

		// UT-SV-CUSTREPO-010
		[Fact]
		public async Task InsertCustomer_ZeroId_ReturnsZeroAndLogsFailed()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var customer = CreateI1();
			var expectedInput = CreateI1();
			scope.Connection.EnqueueScalar(0);

			// Act
			var actual = await scope.Sut.InsertCustomer(customer);

			// Assert
			Assert.Equal(0, actual);
			AssertEntity(expectedInput, customer);
			scope.AssertExecution(
				nameof(CustomerRepository.InsertCustomer), FakeDbOperation.Scalar,
				LogOutcome.Failed,
				InsertParameters(expectedInput));
		}

		// UT-SV-CUSTREPO-011
		[Fact]
		public async Task InsertCustomer_NegativeId_ReturnsNegativeIdAndLogsFailed()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var customer = CreateI1();
			var expectedInput = CreateI1();
			scope.Connection.EnqueueScalar(-1);

			// Act
			var actual = await scope.Sut.InsertCustomer(customer);

			// Assert
			Assert.Equal(-1, actual);
			AssertEntity(expectedInput, customer);
			scope.AssertExecution(
				nameof(CustomerRepository.InsertCustomer), FakeDbOperation.Scalar,
				LogOutcome.Failed,
				InsertParameters(expectedInput));
		}

		// UT-SV-CUSTREPO-012
		[Fact]
		public async Task InsertCustomer_NoScalarResult_ReturnsZeroAndLogsFailed()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false);
			var customer = CreateI1();
			var expectedInput = CreateI1();
			scope.Connection.EnqueueScalar(null);

			// Act
			var actual = await scope.Sut.InsertCustomer(customer);

			// Assert
			Assert.Equal(0, actual);
			AssertEntity(expectedInput, customer);
			scope.AssertExecution(
				nameof(CustomerRepository.InsertCustomer), FakeDbOperation.Scalar,
				LogOutcome.Failed,
				InsertParameters(expectedInput));
		}

		// UT-SV-CUSTREPO-013
		[Fact]
		public async Task InsertCustomer_DatabaseThrows_PropagatesOriginalException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var customer = CreateI1();
			var expectedInput = CreateI1();
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Scalar, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.InsertCustomer(customer));

			// Assert
			Assert.Same(dbException, actual);
			AssertEntity(expectedInput, customer);
			scope.AssertExecution(
				nameof(CustomerRepository.InsertCustomer), FakeDbOperation.Scalar,
				LogOutcome.Failed,
				InsertParameters(expectedInput));
		}

		// UT-SV-CUSTREPO-014
		[Fact]
		public async Task InsertCustomer_StartLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.Start);
			var customer = CreateI1();
			var expectedInput = CreateI1();
			scope.Connection.EnqueueScalar(2001);

			// Act
			var actual = await scope.Sut.InsertCustomer(customer);

			// Assert
			Assert.Equal(2001, actual);
			AssertEntity(expectedInput, customer);
			scope.AssertExecution(
				nameof(CustomerRepository.InsertCustomer), FakeDbOperation.Scalar,
				LogOutcome.Completed,
				InsertParameters(expectedInput));
		}

		// UT-SV-CUSTREPO-015
		[Fact]
		public async Task InsertCustomer_EndLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var customer = CreateI1();
			var expectedInput = CreateI1();
			scope.Connection.EnqueueScalar(2001);

			// Act
			var actual = await scope.Sut.InsertCustomer(customer);

			// Assert
			Assert.Equal(2001, actual);
			AssertEntity(expectedInput, customer);
			scope.AssertExecution(
				nameof(CustomerRepository.InsertCustomer), FakeDbOperation.Scalar,
				LogOutcome.Completed,
				InsertParameters(expectedInput));
		}

		// UT-SV-CUSTREPO-016
		[Fact]
		public async Task InsertCustomer_EndLogThrows_PreservesOriginalDatabaseException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var customer = CreateI1();
			var expectedInput = CreateI1();
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Scalar, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.InsertCustomer(customer));

			// Assert
			Assert.Same(dbException, actual);
			AssertEntity(expectedInput, customer);
			scope.AssertExecution(
				nameof(CustomerRepository.InsertCustomer), FakeDbOperation.Scalar,
				LogOutcome.Failed,
				InsertParameters(expectedInput));
		}

		// UT-SV-CUSTREPO-017
		[Fact]
		public async Task GetCustomerByPhone_SingleRow_ReturnsMappedEntity()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var expected = CreateC1();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCustomerByPhone("09000000001");

			// Assert
			AssertMappedEntity(expected, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerByPhone), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("Phone", "09000000001"));
		}

		// UT-SV-CUSTREPO-018
		[Fact]
		public async Task GetCustomerByPhone_NoRows_ReturnsNull()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false);
			using var table = CreateTable();
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCustomerByPhone("09000000001");

			// Assert
			Assert.Null(actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerByPhone), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("Phone", "09000000001"));
		}

		// UT-SV-CUSTREPO-019
		[Fact]
		public async Task GetCustomerByPhone_MultipleRows_ThrowsInvalidOperationException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var expected = CreateC1();
			using var table = CreateTable(expected, expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await Assert.ThrowsAsync<InvalidOperationException>(
				() => scope.Sut.GetCustomerByPhone("09000000001"));

			// Assert
			Assert.IsType<InvalidOperationException>(actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerByPhone), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("Phone", "09000000001"));
		}

		// UT-SV-CUSTREPO-020
		[Fact]
		public async Task GetCustomerByPhone_DatabaseThrows_PropagatesOriginalException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Reader, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.GetCustomerByPhone("09000000001"));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerByPhone), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("Phone", "09000000001"));
		}

		// UT-SV-CUSTREPO-021
		[Fact]
		public async Task GetCustomerByPhone_StartLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.Start);
			var expected = CreateC1();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCustomerByPhone("09000000001");

			// Assert
			AssertMappedEntity(expected, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerByPhone), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("Phone", "09000000001"));
		}

		// UT-SV-CUSTREPO-022
		[Fact]
		public async Task GetCustomerByPhone_EndLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var expected = CreateC1();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCustomerByPhone("09000000001");

			// Assert
			AssertMappedEntity(expected, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerByPhone), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("Phone", "09000000001"));
		}

		// UT-SV-CUSTREPO-023
		[Fact]
		public async Task GetCustomerByPhone_EndLogThrows_PreservesOriginalDatabaseException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Reader, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.GetCustomerByPhone("09000000001"));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerByPhone), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("Phone", "09000000001"));
		}

		// UT-SV-CUSTREPO-024
		[Fact]
		public async Task GetCustomerByEmail_SingleRow_ReturnsMappedEntity()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var expected = CreateC1();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCustomerByEmail("customer1@example.test");

			// Assert
			AssertMappedEntity(expected, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerByEmail), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("Email", "customer1@example.test"));
		}

		// UT-SV-CUSTREPO-025
		[Fact]
		public async Task GetCustomerByEmail_NoRows_ReturnsNull()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false);
			using var table = CreateTable();
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCustomerByEmail("customer1@example.test");

			// Assert
			Assert.Null(actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerByEmail), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("Email", "customer1@example.test"));
		}

		// UT-SV-CUSTREPO-026
		[Fact]
		public async Task GetCustomerByEmail_MultipleRows_ThrowsInvalidOperationException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var expected = CreateC1();
			using var table = CreateTable(expected, expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await Assert.ThrowsAsync<InvalidOperationException>(
				() => scope.Sut.GetCustomerByEmail("customer1@example.test"));

			// Assert
			Assert.IsType<InvalidOperationException>(actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerByEmail), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("Email", "customer1@example.test"));
		}

		// UT-SV-CUSTREPO-027
		[Fact]
		public async Task GetCustomerByEmail_DatabaseThrows_PropagatesOriginalException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Reader, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.GetCustomerByEmail("customer1@example.test"));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerByEmail), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("Email", "customer1@example.test"));
		}

		// UT-SV-CUSTREPO-028
		[Fact]
		public async Task GetCustomerByEmail_StartLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.Start);
			var expected = CreateC1();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCustomerByEmail("customer1@example.test");

			// Assert
			AssertMappedEntity(expected, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerByEmail), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("Email", "customer1@example.test"));
		}

		// UT-SV-CUSTREPO-029
		[Fact]
		public async Task GetCustomerByEmail_EndLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var expected = CreateC1();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCustomerByEmail("customer1@example.test");

			// Assert
			AssertMappedEntity(expected, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerByEmail), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("Email", "customer1@example.test"));
		}

		// UT-SV-CUSTREPO-030
		[Fact]
		public async Task GetCustomerByEmail_EndLogThrows_PreservesOriginalDatabaseException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Reader, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.GetCustomerByEmail("customer1@example.test"));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerByEmail), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("Email", "customer1@example.test"));
		}

		// UT-SV-CUSTREPO-031
		[Fact]
		public async Task UpdateCustomerKycStatus_OneRow_ReturnsOneAndLogsCompleted()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.UpdateCustomerKycStatus(1001, KYCStatus.Passed, D2);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateCustomerKycStatus), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CustomerId", 1001),
				("KYCStatus", 1),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-032
		[Fact]
		public async Task UpdateCustomerKycStatus_ZeroRows_ReturnsZeroAndLogsFailed()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false);
			scope.Connection.EnqueueNonQuery(0);

			// Act
			var actual = await scope.Sut.UpdateCustomerKycStatus(1001, KYCStatus.Refused, D2);

			// Assert
			Assert.Equal(0, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateCustomerKycStatus), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CustomerId", 1001),
				("KYCStatus", 2),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-033
		[Fact]
		public async Task UpdateCustomerKycStatus_MultipleRows_ReturnsCountAndLogsFailed()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(2);

			// Act
			var actual = await scope.Sut.UpdateCustomerKycStatus(1001, KYCStatus.Passed, D2);

			// Assert
			Assert.Equal(2, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateCustomerKycStatus), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CustomerId", 1001),
				("KYCStatus", 1),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-034
		[Fact]
		public async Task UpdateCustomerKycStatus_DatabaseThrows_PropagatesOriginalException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.NonQuery, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.UpdateCustomerKycStatus(1001, KYCStatus.Passed, D2));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateCustomerKycStatus), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CustomerId", 1001),
				("KYCStatus", 1),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-035
		[Fact]
		public async Task UpdateCustomerKycStatus_StartLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.Start);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.UpdateCustomerKycStatus(1001, KYCStatus.Passed, D2);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateCustomerKycStatus), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CustomerId", 1001),
				("KYCStatus", 1),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-036
		[Fact]
		public async Task UpdateCustomerKycStatus_EndLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.UpdateCustomerKycStatus(1001, KYCStatus.Passed, D2);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateCustomerKycStatus), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CustomerId", 1001),
				("KYCStatus", 1),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-037
		[Fact]
		public async Task UpdateCustomerKycStatus_EndLogThrows_PreservesOriginalDatabaseException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.NonQuery, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.UpdateCustomerKycStatus(1001, KYCStatus.Passed, D2));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateCustomerKycStatus), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CustomerId", 1001),
				("KYCStatus", 1),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-038
		[Fact]
		public async Task UpdateBasicProfile_OneRow_ReturnsOneAndLogsCompleted()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.UpdateBasicProfile(1001, "Test Customer Updated", (short)1, B2, D2);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateBasicProfile), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CustomerId", 1001),
				("Name", "Test Customer Updated"),
				("Gender", (short)1),
				("BirthDate", ExpectedB2),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-039
		[Fact]
		public async Task UpdateBasicProfile_NullGender_ReturnsOneAndLogsCompleted()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.UpdateBasicProfile(1001, "Test Customer Updated", null, B2, D2);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateBasicProfile), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CustomerId", 1001),
				("Name", "Test Customer Updated"),
				("Gender", DBNull.Value),
				("BirthDate", ExpectedB2),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-040
		[Fact]
		public async Task UpdateBasicProfile_ZeroRows_ReturnsZeroAndLogsFailed()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false);
			scope.Connection.EnqueueNonQuery(0);

			// Act
			var actual = await scope.Sut.UpdateBasicProfile(1001, "Test Customer Updated", (short)1, B2, D2);

			// Assert
			Assert.Equal(0, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateBasicProfile), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CustomerId", 1001),
				("Name", "Test Customer Updated"),
				("Gender", (short)1),
				("BirthDate", ExpectedB2),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-041
		[Fact]
		public async Task UpdateBasicProfile_MultipleRows_ReturnsCountAndLogsFailed()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(2);

			// Act
			var actual = await scope.Sut.UpdateBasicProfile(1001, "Test Customer Updated", (short)1, B2, D2);

			// Assert
			Assert.Equal(2, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateBasicProfile), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CustomerId", 1001),
				("Name", "Test Customer Updated"),
				("Gender", (short)1),
				("BirthDate", ExpectedB2),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-042
		[Fact]
		public async Task UpdateBasicProfile_DatabaseThrows_PropagatesOriginalException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.NonQuery, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.UpdateBasicProfile(1001, "Test Customer Updated", (short)1, B2, D2));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateBasicProfile), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CustomerId", 1001),
				("Name", "Test Customer Updated"),
				("Gender", (short)1),
				("BirthDate", ExpectedB2),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-043
		[Fact]
		public async Task UpdateBasicProfile_StartLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.Start);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.UpdateBasicProfile(1001, "Test Customer Updated", (short)1, B2, D2);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateBasicProfile), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CustomerId", 1001),
				("Name", "Test Customer Updated"),
				("Gender", (short)1),
				("BirthDate", ExpectedB2),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-044
		[Fact]
		public async Task UpdateBasicProfile_EndLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.UpdateBasicProfile(1001, "Test Customer Updated", (short)1, B2, D2);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateBasicProfile), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CustomerId", 1001),
				("Name", "Test Customer Updated"),
				("Gender", (short)1),
				("BirthDate", ExpectedB2),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-045
		[Fact]
		public async Task UpdateBasicProfile_EndLogThrows_PreservesOriginalDatabaseException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.NonQuery, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.UpdateBasicProfile(1001, "Test Customer Updated", (short)1, B2, D2));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateBasicProfile), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CustomerId", 1001),
				("Name", "Test Customer Updated"),
				("Gender", (short)1),
				("BirthDate", ExpectedB2),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-046
		[Fact]
		public async Task UpdateIdentityDocument_OneRow_ReturnsOneAndLogsCompleted()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.UpdateIdentityDocument(1001, (short)1, "TEST-ID-UPDATED", D2);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateIdentityDocument), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CustomerId", 1001),
				("IdType", (short)1),
				("IdNumber", "TEST-ID-UPDATED"),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-047
		[Fact]
		public async Task UpdateIdentityDocument_NullIdType_ReturnsOneAndLogsCompleted()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.UpdateIdentityDocument(1001, null, "TEST-ID-UPDATED", D2);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateIdentityDocument), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CustomerId", 1001),
				("IdType", DBNull.Value),
				("IdNumber", "TEST-ID-UPDATED"),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-048
		[Fact]
		public async Task UpdateIdentityDocument_ZeroRows_ReturnsZeroAndLogsFailed()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false);
			scope.Connection.EnqueueNonQuery(0);

			// Act
			var actual = await scope.Sut.UpdateIdentityDocument(1001, (short)1, "TEST-ID-UPDATED", D2);

			// Assert
			Assert.Equal(0, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateIdentityDocument), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CustomerId", 1001),
				("IdType", (short)1),
				("IdNumber", "TEST-ID-UPDATED"),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-049
		[Fact]
		public async Task UpdateIdentityDocument_MultipleRows_ReturnsCountAndLogsFailed()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(2);

			// Act
			var actual = await scope.Sut.UpdateIdentityDocument(1001, (short)1, "TEST-ID-UPDATED", D2);

			// Assert
			Assert.Equal(2, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateIdentityDocument), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CustomerId", 1001),
				("IdType", (short)1),
				("IdNumber", "TEST-ID-UPDATED"),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-050
		[Fact]
		public async Task UpdateIdentityDocument_DatabaseThrows_PropagatesOriginalException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.NonQuery, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.UpdateIdentityDocument(1001, (short)1, "TEST-ID-UPDATED", D2));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateIdentityDocument), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CustomerId", 1001),
				("IdType", (short)1),
				("IdNumber", "TEST-ID-UPDATED"),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-051
		[Fact]
		public async Task UpdateIdentityDocument_StartLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.Start);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.UpdateIdentityDocument(1001, (short)1, "TEST-ID-UPDATED", D2);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateIdentityDocument), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CustomerId", 1001),
				("IdType", (short)1),
				("IdNumber", "TEST-ID-UPDATED"),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-052
		[Fact]
		public async Task UpdateIdentityDocument_EndLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.UpdateIdentityDocument(1001, (short)1, "TEST-ID-UPDATED", D2);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateIdentityDocument), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CustomerId", 1001),
				("IdType", (short)1),
				("IdNumber", "TEST-ID-UPDATED"),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-053
		[Fact]
		public async Task UpdateIdentityDocument_EndLogThrows_PreservesOriginalDatabaseException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.NonQuery, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.UpdateIdentityDocument(1001, (short)1, "TEST-ID-UPDATED", D2));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateIdentityDocument), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CustomerId", 1001),
				("IdType", (short)1),
				("IdNumber", "TEST-ID-UPDATED"),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-054
		[Fact]
		public async Task UpdateContactInfo_OneRow_ReturnsOneAndLogsCompleted()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.UpdateContactInfo(1001, "Test Address Updated", "09000000009", "updated@example.test", D2);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateContactInfo), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CustomerId", 1001),
				("Address", "Test Address Updated"),
				("Phone", "09000000009"),
				("Email", "updated@example.test"),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-055
		[Fact]
		public async Task UpdateContactInfo_MixedNullFields_ReturnsOneAndLogsCompleted()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.UpdateContactInfo(1001, "Test Address Updated", null, "updated@example.test", D2);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateContactInfo), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CustomerId", 1001),
				("Address", "Test Address Updated"),
				("Phone", DBNull.Value),
				("Email", "updated@example.test"),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-056
		[Fact]
		public async Task UpdateContactInfo_AllNullFields_ReturnsOneAndLogsCompleted()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.UpdateContactInfo(1001, null, null, null, D2);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateContactInfo), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CustomerId", 1001),
				("Address", DBNull.Value),
				("Phone", DBNull.Value),
				("Email", DBNull.Value),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-057
		[Fact]
		public async Task UpdateContactInfo_ZeroRows_ReturnsZeroAndLogsFailed()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false);
			scope.Connection.EnqueueNonQuery(0);

			// Act
			var actual = await scope.Sut.UpdateContactInfo(1001, "Test Address Updated", "09000000009", "updated@example.test", D2);

			// Assert
			Assert.Equal(0, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateContactInfo), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CustomerId", 1001),
				("Address", "Test Address Updated"),
				("Phone", "09000000009"),
				("Email", "updated@example.test"),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-058
		[Fact]
		public async Task UpdateContactInfo_MultipleRows_ReturnsCountAndLogsFailed()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(2);

			// Act
			var actual = await scope.Sut.UpdateContactInfo(1001, "Test Address Updated", "09000000009", "updated@example.test", D2);

			// Assert
			Assert.Equal(2, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateContactInfo), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CustomerId", 1001),
				("Address", "Test Address Updated"),
				("Phone", "09000000009"),
				("Email", "updated@example.test"),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-059
		[Fact]
		public async Task UpdateContactInfo_DatabaseThrows_PropagatesOriginalException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.NonQuery, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.UpdateContactInfo(1001, "Test Address Updated", "09000000009", "updated@example.test", D2));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateContactInfo), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CustomerId", 1001),
				("Address", "Test Address Updated"),
				("Phone", "09000000009"),
				("Email", "updated@example.test"),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-060
		[Fact]
		public async Task UpdateContactInfo_StartLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.Start);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.UpdateContactInfo(1001, "Test Address Updated", "09000000009", "updated@example.test", D2);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateContactInfo), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CustomerId", 1001),
				("Address", "Test Address Updated"),
				("Phone", "09000000009"),
				("Email", "updated@example.test"),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-061
		[Fact]
		public async Task UpdateContactInfo_EndLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.UpdateContactInfo(1001, "Test Address Updated", "09000000009", "updated@example.test", D2);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateContactInfo), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CustomerId", 1001),
				("Address", "Test Address Updated"),
				("Phone", "09000000009"),
				("Email", "updated@example.test"),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-062
		[Fact]
		public async Task UpdateContactInfo_EndLogThrows_PreservesOriginalDatabaseException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.NonQuery, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.UpdateContactInfo(1001, "Test Address Updated", "09000000009", "updated@example.test", D2));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.UpdateContactInfo), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CustomerId", 1001),
				("Address", "Test Address Updated"),
				("Phone", "09000000009"),
				("Email", "updated@example.test"),
				("UpdateAt", D2));
		}

		// UT-SV-CUSTREPO-063
		[Fact]
		public async Task RemoveCustomer_OneRow_ReturnsOneAndLogsCompleted()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.RemoveCustomer(1001, true, "withdrawal", D3);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.RemoveCustomer), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CustomerId", 1001),
				("IsDeleted", true),
				("DeletedReason", "withdrawal"),
				("DeletedAt", D3));
		}

		// UT-SV-CUSTREPO-064
		[Fact]
		public async Task RemoveCustomer_NullDeletedReason_ReturnsOneAndLogsCompleted()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.RemoveCustomer(1001, true, null, D3);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.RemoveCustomer), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CustomerId", 1001),
				("IsDeleted", true),
				("DeletedReason", DBNull.Value),
				("DeletedAt", D3));
		}

		// UT-SV-CUSTREPO-065
		[Fact]
		public async Task RemoveCustomer_ZeroRows_ReturnsZeroAndLogsFailed()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: false);
			scope.Connection.EnqueueNonQuery(0);

			// Act
			var actual = await scope.Sut.RemoveCustomer(1001, false, "withdrawal", D3);

			// Assert
			Assert.Equal(0, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.RemoveCustomer), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CustomerId", 1001),
				("IsDeleted", false),
				("DeletedReason", "withdrawal"),
				("DeletedAt", D3));
		}

		// UT-SV-CUSTREPO-066
		[Fact]
		public async Task RemoveCustomer_MultipleRows_ReturnsCountAndLogsFailed()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			scope.Connection.EnqueueNonQuery(2);

			// Act
			var actual = await scope.Sut.RemoveCustomer(1001, true, "withdrawal", D3);

			// Assert
			Assert.Equal(2, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.RemoveCustomer), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CustomerId", 1001),
				("IsDeleted", true),
				("DeletedReason", "withdrawal"),
				("DeletedAt", D3));
		}

		// UT-SV-CUSTREPO-067
		[Fact]
		public async Task RemoveCustomer_DatabaseThrows_PropagatesOriginalException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.NonQuery, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.RemoveCustomer(1001, true, "withdrawal", D3));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.RemoveCustomer), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CustomerId", 1001),
				("IsDeleted", true),
				("DeletedReason", "withdrawal"),
				("DeletedAt", D3));
		}

		// UT-SV-CUSTREPO-068
		[Fact]
		public async Task RemoveCustomer_StartLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.Start);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.RemoveCustomer(1001, true, "withdrawal", D3);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.RemoveCustomer), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CustomerId", 1001),
				("IsDeleted", true),
				("DeletedReason", "withdrawal"),
				("DeletedAt", D3));
		}

		// UT-SV-CUSTREPO-069
		[Fact]
		public async Task RemoveCustomer_EndLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			scope.Connection.EnqueueNonQuery(1);

			// Act
			var actual = await scope.Sut.RemoveCustomer(1001, true, "withdrawal", D3);

			// Assert
			Assert.Equal(1, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.RemoveCustomer), FakeDbOperation.NonQuery,
				LogOutcome.Completed,
				("CustomerId", 1001),
				("IsDeleted", true),
				("DeletedReason", "withdrawal"),
				("DeletedAt", D3));
		}

		// UT-SV-CUSTREPO-070
		[Fact]
		public async Task RemoveCustomer_EndLogThrows_PreservesOriginalDatabaseException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.NonQuery, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.RemoveCustomer(1001, true, "withdrawal", D3));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.RemoveCustomer), FakeDbOperation.NonQuery,
				LogOutcome.Failed,
				("CustomerId", 1001),
				("IsDeleted", true),
				("DeletedReason", "withdrawal"),
				("DeletedAt", D3));
		}

		// UT-SV-CUSTREPO-071
		[Fact]
		public async Task GetCustomerByIdForUpdate_SingleRow_ReturnsMappedEntity()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var expected = CreateC1();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCustomerByIdForUpdate(1001);

			// Assert
			AssertMappedEntity(expected, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerByIdForUpdate), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("Id", 1001));
		}

		// UT-SV-CUSTREPO-072
		[Fact]
		public async Task GetCustomerByIdForUpdate_DeletedRow_ReturnsMappedEntity()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var expected = CreateC3();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCustomerByIdForUpdate(1003);

			// Assert
			AssertMappedEntity(expected, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerByIdForUpdate), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("Id", 1003));
		}

		// UT-SV-CUSTREPO-073
		[Fact]
		public async Task GetCustomerByIdForUpdate_NoRows_ReturnsNull()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			using var table = CreateTable();
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCustomerByIdForUpdate(1001);

			// Assert
			Assert.Null(actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerByIdForUpdate), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("Id", 1001));
		}

		// UT-SV-CUSTREPO-074
		[Fact]
		public async Task GetCustomerByIdForUpdate_MultipleRows_ThrowsInvalidOperationException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var expected = CreateC1();
			using var table = CreateTable(expected, expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await Assert.ThrowsAsync<InvalidOperationException>(
				() => scope.Sut.GetCustomerByIdForUpdate(1001));

			// Assert
			Assert.IsType<InvalidOperationException>(actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerByIdForUpdate), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("Id", 1001));
		}

		// UT-SV-CUSTREPO-075
		[Fact]
		public async Task GetCustomerByIdForUpdate_DatabaseThrows_PropagatesOriginalException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Reader, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.GetCustomerByIdForUpdate(1001));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerByIdForUpdate), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("Id", 1001));
		}

		// UT-SV-CUSTREPO-076
		[Fact]
		public async Task GetCustomerByIdForUpdate_StartLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.Start);
			var expected = CreateC1();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCustomerByIdForUpdate(1001);

			// Assert
			AssertMappedEntity(expected, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerByIdForUpdate), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("Id", 1001));
		}

		// UT-SV-CUSTREPO-077
		[Fact]
		public async Task GetCustomerByIdForUpdate_EndLogThrows_PreservesSuccessfulResult()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var expected = CreateC1();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			var actual = await scope.Sut.GetCustomerByIdForUpdate(1001);

			// Assert
			AssertMappedEntity(expected, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerByIdForUpdate), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("Id", 1001));
		}

		// UT-SV-CUSTREPO-078
		[Fact]
		public async Task GetCustomerByIdForUpdate_EndLogThrows_PreservesOriginalDatabaseException()
		{
			// Arrange
			var scope = new RepositoryTestScope(useTransaction: true, logFailure: LogFailure.End);
			var dbException = new TimeoutException("Simulated DB failure.");
			scope.Connection.EnqueueException(FakeDbOperation.Reader, dbException);

			// Act
			var actual = await Assert.ThrowsAsync<TimeoutException>(
				() => scope.Sut.GetCustomerByIdForUpdate(1001));

			// Assert
			Assert.Same(dbException, actual);
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerByIdForUpdate), FakeDbOperation.Reader,
				LogOutcome.Failed,
				("Id", 1001));
		}

		// UT-SV-CUSTREPO-079
		[Fact]
		public async Task DataAccess_Reassigned_UsesNewConnectionAndTransaction()
		{
			// Arrange
			var originalConnection = new FakeDbConnection();
			var originalDataAccess = RepositoryTestHelper.CreateDataAccessMock(originalConnection);
			var scope = new RepositoryTestScope(useTransaction: true);
			ICustomerRepository sut = new CustomerRepository(
				originalDataAccess.Object, scope.Logger.Object);
			var expected = CreateC1();
			using var table = CreateTable(expected);
			scope.Connection.EnqueueReader(table);

			// Act
			sut.DataAccess = scope.DataAccess.Object;
			var actual = await sut.GetCustomerById(1001);

			// Assert
			AssertMappedEntity(expected, actual);
			Assert.Empty(originalConnection.Executions);
			Assert.Equal(0, originalConnection.PendingCount);
			Assert.Equal(0, originalConnection.OpenCount);
			Assert.Equal(0, originalConnection.CloseCount);
			originalDataAccess.VerifyNoOtherCalls();
			scope.AssertExecution(
				nameof(CustomerRepository.GetCustomerById), FakeDbOperation.Reader,
				LogOutcome.Completed,
				("Id", 1001));
		}

		#endregion

		#region 共通テストデータ（仕様書 3.2 / 3.3）

		// Reader 的原始数据保留 null；映射期待值与注册输入不同。
		private static CustomerEntity CreateC1()
		{
			return new CustomerEntity
			{
				CustomerId = 1001,
				Name = "Test Customer",
				Gender = Gender.female,
				BirthDate = B1,
				IDType = IDType.Passport,
				IDNumber = "TEST-ID-001",
				Address = "Test Address",
				Phone = "09000000001",
				Email = "customer1@example.test",
				KYCStatus = KYCStatus.Passed,
				CreatedAt = D1,
				UpdatedAt = D2,
				DeletedAt = null,
				IsDeleted = false,
				DeletedReason = null
			};
		}

		private static CustomerEntity CreateC2()
		{
			return new CustomerEntity
			{
				CustomerId = 1002,
				Name = "Nullable Customer",
				Gender = null,
				BirthDate = B3,
				IDType = null,
				IDNumber = null,
				Address = null,
				Phone = null,
				Email = null,
				KYCStatus = null,
				CreatedAt = null,
				UpdatedAt = null,
				DeletedAt = null,
				IsDeleted = false,
				DeletedReason = null
			};
		}

		private static CustomerEntity CreateC3()
		{
			return new CustomerEntity
			{
				CustomerId = 1003,
				Name = "Deleted Customer",
				Gender = Gender.male,
				BirthDate = B1,
				IDType = IDType.ResidenceCard,
				IDNumber = "TEST-ID-003",
				Address = "Deleted Address",
				Phone = "09000000003",
				Email = "customer3@example.test",
				KYCStatus = KYCStatus.Refused,
				CreatedAt = D1,
				UpdatedAt = D2,
				DeletedAt = D3,
				IsDeleted = true,
				DeletedReason = "withdrawal"
			};
		}

		private static CustomerEntity CreateI1()
		{
			var customer = CreateC1();
			customer.CustomerId = 0;
			return customer;
		}

		private static CustomerEntity CreateI2()
		{
			var customer = CreateC2();
			customer.CustomerId = 0;
			customer.CreatedAt = D1;
			return customer;
		}

		/// <summary>
		/// 使用 CLR 属性名构造 Reader 数据，不修改 Dapper 的全局配置。
		/// 0 件结果也使用相同的列定义。
		/// </summary>
		private static DataTable CreateTable(params CustomerEntity[] rows)
		{
			var table = new DataTable();
			table.Columns.Add(nameof(CustomerEntity.CustomerId), typeof(int));
			table.Columns.Add(nameof(CustomerEntity.Name), typeof(string));
			table.Columns.Add(nameof(CustomerEntity.Gender), typeof(int));
			table.Columns.Add(nameof(CustomerEntity.BirthDate), typeof(DateTime))
				.DateTimeMode = DataSetDateTime.Unspecified;
			table.Columns.Add(nameof(CustomerEntity.IDType), typeof(int));
			table.Columns.Add(nameof(CustomerEntity.IDNumber), typeof(string));
			table.Columns.Add(nameof(CustomerEntity.Address), typeof(string));
			table.Columns.Add(nameof(CustomerEntity.Phone), typeof(string));
			table.Columns.Add(nameof(CustomerEntity.Email), typeof(string));
			table.Columns.Add(nameof(CustomerEntity.KYCStatus), typeof(int));
			table.Columns.Add(nameof(CustomerEntity.CreatedAt), typeof(DateTime))
				.DateTimeMode = DataSetDateTime.Utc;
			table.Columns.Add(nameof(CustomerEntity.UpdatedAt), typeof(DateTime))
				.DateTimeMode = DataSetDateTime.Utc;
			table.Columns.Add(nameof(CustomerEntity.DeletedAt), typeof(DateTime))
				.DateTimeMode = DataSetDateTime.Utc;
			table.Columns.Add(nameof(CustomerEntity.IsDeleted), typeof(bool));
			table.Columns.Add(nameof(CustomerEntity.DeletedReason), typeof(string));

			foreach (var row in rows)
			{
				table.Rows.Add(
					row.CustomerId,
					row.Name,
					EnumDbValue(row.Gender),
					row.BirthDate,
					EnumDbValue(row.IDType),
					DbValue(row.IDNumber),
					DbValue(row.Address),
					DbValue(row.Phone),
					DbValue(row.Email),
					EnumDbValue(row.KYCStatus),
					DbValue(row.CreatedAt),
					DbValue(row.UpdatedAt),
					DbValue(row.DeletedAt),
					row.IsDeleted,
					DbValue(row.DeletedReason));
			}

			return table;
		}

		private static object DbValue(object? value)
		{
			return value ?? DBNull.Value;
		}

		private static object EnumDbValue<T>(T? value) where T : struct, Enum
		{
			return value.HasValue ? (object)Convert.ToInt32(value.Value) : DBNull.Value;
		}

		private static (string Name, object? Value)[] InsertParameters(CustomerEntity expected)
		{
			// CR-04：CreatedAt 与 UpdatedAt 独立确认；没有 SQL 引用的属性不应传递。
			return new (string Name, object? Value)[]
			{
				("Name", expected.Name),
				("Gender", EnumDbValue(expected.Gender)),
				("BirthDate", expected.BirthDate),
				("IDType", EnumDbValue(expected.IDType)),
				("IDNumber", DbValue(expected.IDNumber)),
				("Address", DbValue(expected.Address)),
				("Phone", DbValue(expected.Phone)),
				("Email", DbValue(expected.Email)),
				("KYCStatus", EnumDbValue(expected.KYCStatus)),
				("CreatedAt", DbValue(expected.CreatedAt)),
				("UpdatedAt", DbValue(expected.UpdatedAt))
			};
		}

		#endregion

		#region 共通 Assert

		/// <summary>
		/// Dapper 默认 ApplyNullValues=false：数据库 NULL 不覆盖字符串属性的初始值。
		/// 原始 DataTable 行仍保留 DBNull.Value，不修改 Dapper 全局设置。
		/// </summary>
		private static void AssertMappedEntity(CustomerEntity expected, CustomerEntity? actual)
		{
			AssertEntity(expected, actual, mapped: true);
		}

		/// <summary>
		/// 验证映射结果的全部15个属性或注册输入对象未被修改。
		/// </summary>
		private static void AssertEntity(CustomerEntity expected, CustomerEntity? actual, bool mapped = false)
		{
			Assert.NotNull(actual);
			Assert.Equal(expected.CustomerId, actual.CustomerId);
			Assert.Equal(expected.Name, actual.Name);
			Assert.Equal(expected.Gender, actual.Gender);
			Assert.Equal(expected.BirthDate, actual.BirthDate);
			Assert.Equal(expected.BirthDate.Kind, actual.BirthDate.Kind);
			Assert.Equal(expected.IDType, actual.IDType);
			Assert.Equal(mapped ? expected.IDNumber ?? string.Empty : expected.IDNumber, actual.IDNumber);
			Assert.Equal(mapped ? expected.Address ?? string.Empty : expected.Address, actual.Address);
			Assert.Equal(mapped ? expected.Phone ?? string.Empty : expected.Phone, actual.Phone);
			Assert.Equal(mapped ? expected.Email ?? string.Empty : expected.Email, actual.Email);
			Assert.Equal(expected.KYCStatus, actual.KYCStatus);
			Assert.Equal(expected.CreatedAt, actual.CreatedAt);
			Assert.Equal(expected.CreatedAt?.Kind, actual.CreatedAt?.Kind);
			Assert.Equal(expected.UpdatedAt, actual.UpdatedAt);
			Assert.Equal(expected.UpdatedAt?.Kind, actual.UpdatedAt?.Kind);
			Assert.Equal(expected.DeletedAt, actual.DeletedAt);
			Assert.Equal(expected.DeletedAt?.Kind, actual.DeletedAt?.Kind);
			Assert.Equal(expected.IsDeleted, actual.IsDeleted);
			Assert.Equal(mapped ? expected.DeletedReason ?? string.Empty : expected.DeletedReason, actual.DeletedReason);
		}

		#endregion
		#region 共通测试执行环境

		private enum LogFailure
		{
			None,
			Start,
			End
		}

		private sealed record LogAttempt(
			LogLevel Level,
			object? State,
			int ExecutionCount,
			bool Throws);

		/// <summary>
		/// 每个测试用例独立创建的 Moq + ADO.NET Fake 环境。
		/// </summary>
		private sealed class RepositoryTestScope
		{
			private const string StartFormat = "START {Operation}";
			private const string EndFormat =
				"END {Operation} {Outcome} ElapsedMilliseconds={ElapsedMilliseconds} ErrorCode={ErrorCode}";

			private readonly List<LogAttempt> _logAttempts = new();
			private readonly LogFailure _logFailure;
			private readonly InvalidOperationException _logException =
				new("Simulated logging failure.");

			public FakeDbConnection Connection { get; }
			public DbTransaction? Transaction { get; }
			public Mock<IDataAccess> DataAccess { get; }
			public Mock<ILogger<CustomerRepository>> Logger { get; }
			public CustomerRepository Sut { get; }

			public RepositoryTestScope(
				bool useTransaction,
				LogFailure logFailure = LogFailure.None)
			{
				_logFailure = logFailure;
				Connection = new FakeDbConnection();
				Transaction = useTransaction
					? RepositoryTestHelper.CreateTransactionMock(Connection).Object
					: null;
				DataAccess = RepositoryTestHelper.CreateDataAccessMock(Connection, Transaction);
				Logger = RepositoryTestHelper.CreateLoggerMock<CustomerRepository>();

				Logger.Setup(x => x.Log(
						It.IsAny<LogLevel>(),
						It.IsAny<EventId>(),
						It.IsAny<It.IsAnyType>(),
						It.IsAny<Exception?>(),
						It.IsAny<Func<It.IsAnyType, Exception?, string>>()))
					.Callback(new InvocationAction(invocation =>
					{
						var level = (LogLevel)invocation.Arguments[0]!;
						var state = invocation.Arguments[2];
						var format = GetOriginalFormat(state);

						var shouldThrow =
							(_logFailure == LogFailure.Start && format == StartFormat)
							|| (_logFailure == LogFailure.End && format == EndFormat);

						// 只记录调用当时的信息，不在 Callback 内执行 Assert，
						// 防止 TryWriteLog 捕获 Xunit 的断言异常。
						_logAttempts.Add(new LogAttempt(
							level, state, Connection.Executions.Count, shouldThrow));

						if (shouldThrow)
						{
							throw _logException;
						}
					}));

				Sut = new CustomerRepository(DataAccess.Object, Logger.Object);
			}

			/// <summary>
			/// 验证 SQL、参数、执行次数、事务传递及日志输出（A-01～A-07）。
			/// </summary>
			public void AssertExecution(
				string operation,
				FakeDbOperation dbOperation,
				LogOutcome outcome,
				params (string Name, object? Value)[] expectedParameters)
			{
				// A-01 / A-03：真实产品 SQL 和 Fake 命令执行记录。
				var execution = Assert.Single(Connection.Executions);
				var sqlName = operation == nameof(CustomerRepository.UpdateCustomerKycStatus)
					? "UpdateCustomerKyc"
					: operation;
				Assert.Equal(dbOperation, execution.Operation);
				Assert.Equal(
					RepositoryTestHelper.ReadSql("Customer", sqlName),
					execution.CommandText);
				Assert.Equal(CommandType.Text, execution.CommandType);

				// 除了与真实 SQL 内容比较，独立确认改修要求与锁定查询的 SQL 文面。
				AssertSqlContract(operation, execution.CommandText);
				Assert.Equal(0, Connection.PendingCount);
				Assert.Equal(0, Connection.OpenCount);
				Assert.Equal(0, Connection.CloseCount);

				// A-02：参数名称和值全部一致，且无遗漏或多余参数。
				Assert.Equal(expectedParameters.Length, execution.Parameters.Count);
				foreach (var expected in expectedParameters)
				{
					var parameter = Assert.Single(
						execution.Parameters, p => p.Name == expected.Name);
					Assert.Equal(expected.Value, parameter.Value);
				}

				// A-11：CR-03。绑定值、DateTimeKind 和 DbType 均在实际 Fake 命令上确认。
				if (operation == nameof(CustomerRepository.UpdateBasicProfile))
				{
					var birthDate = Assert.Single(execution.Parameters, p => p.Name == "BirthDate");
					var value = Assert.IsType<DateTime>(birthDate.Value);
					Assert.Equal(ExpectedB2, value);
					Assert.Equal(DateTimeKind.Unspecified, value.Kind);
					Assert.Equal(DbType.Date, birthDate.DbType);
				}

				// A-04：Repository 只取得并传递已有连接及事务。
				if (Transaction is null)
				{
					Assert.Null(execution.Transaction);
				}
				else
				{
					Assert.Same(Transaction, execution.Transaction);
				}

				DataAccess.VerifyGet(x => x.DbConnection, Times.Once());
				DataAccess.VerifyGet(x => x.DbTransaction, Times.Once());
				DataAccess.Verify(x => x.Commit(), Times.Never());
				DataAccess.Verify(x => x.Rollback(), Times.Never());
				DataAccess.Verify(x => x.Dispose(), Times.Never());
				DataAccess.VerifyNoOtherCalls();

				// A-05～A-07：验证日志尝试次数、结构化字段、顺序及指定异常。
				Assert.Collection(
					_logAttempts,
					start =>
					{
						Assert.Equal(LogLevel.Debug, start.Level);
						Assert.Equal(0, start.ExecutionCount);
						Assert.Equal(_logFailure == LogFailure.Start, start.Throws);

						var values = GetLogValues(start.State);
						Assert.Equal(StartFormat, Assert.IsType<string>(values["{OriginalFormat}"]));
						Assert.Equal(operation, Assert.IsType<string>(values["Operation"]));
					},
					end =>
					{
						Assert.Equal(LogLevel.Debug, end.Level);
						Assert.Equal(1, end.ExecutionCount);
						Assert.Equal(_logFailure == LogFailure.End, end.Throws);

						var values = GetLogValues(end.State);
						Assert.Equal(EndFormat, Assert.IsType<string>(values["{OriginalFormat}"]));
						Assert.Equal(operation, Assert.IsType<string>(values["Operation"]));
						Assert.Equal(outcome, Assert.IsType<LogOutcome>(values["Outcome"]));
						var elapsed = Assert.IsType<long>(values["ElapsedMilliseconds"]);
						Assert.True(elapsed >= 0);
						Assert.Null(values["ErrorCode"]);
					});

				Logger.Verify(x => x.Log(
					It.IsAny<LogLevel>(),
					It.IsAny<EventId>(),
					It.IsAny<It.IsAnyType>(),
					It.IsAny<Exception?>(),
					It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
					Times.Exactly(2));
				Logger.VerifyNoOtherCalls();
			}

			private static void AssertSqlContract(string operation, string sql)
			{
				if (operation == nameof(CustomerRepository.GetCustomerById))
				{
					Assert.Matches(@"(?i)\bcustomer_id\s*=\s*@Id\b", sql);
					Assert.DoesNotMatch(@"(?i)@CustomerId\b", sql);
				}
				else if (operation == nameof(CustomerRepository.InsertCustomer))
				{
					Assert.Matches(@"(?i)\bupdated_at\b", sql);
					Assert.Matches(@"(?i)@UpdatedAt\b", sql);
				}
				else if (operation == nameof(CustomerRepository.GetCustomerByIdForUpdate))
				{
					Assert.Matches(@"(?i)\bcustomer_id\s*=\s*@Id\b", sql);
					Assert.Matches(@"(?i)\bFOR\s+UPDATE\b", sql);
					Assert.DoesNotMatch(@"(?i)\bis_deleted\s*=\s*false\b", sql);
				}
			}

			private static string? GetOriginalFormat(object? state)
			{
				// 本方法在 Callback 中调用：无法识别的 State 由事后的 Assert 检出。
				if (state is IEnumerable<KeyValuePair<string, object?>> values)
				{
					return values.FirstOrDefault(x => x.Key == "{OriginalFormat}").Value as string;
				}

				return null;
			}

			private static Dictionary<string, object?> GetLogValues(object? state)
			{
				var values = Assert.IsAssignableFrom<IEnumerable<KeyValuePair<string, object?>>>(state);
				return values.ToDictionary(x => x.Key, x => x.Value);
			}
		}

		#endregion
	}
}