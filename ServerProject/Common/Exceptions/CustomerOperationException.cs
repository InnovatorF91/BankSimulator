using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ServerProject.Common
{
	public class CustomerOperationException : Exception
	{
		[ExcludeFromCodeCoverage]
		public CustomerErrorCode ErrorCode { get; }

		public CustomerOperationException(
			CustomerErrorCode errorCode,
			string message) : base(message)
		{
			ErrorCode = errorCode;
		}

		public CustomerOperationException(
			CustomerErrorCode errorCode,
			string message,
			Exception innerException) : base(message, innerException)
		{
			ErrorCode = errorCode;
		}
	}
}