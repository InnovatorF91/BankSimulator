using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ServerProject.Common
{
	public class TransactionOperationException : Exception
	{
		[ExcludeFromCodeCoverage]
		public TransactionErrorCode ErrorCode { get; }

		public TransactionOperationException(
			TransactionErrorCode errorCode,
			string message)
			: base(message)
		{
			ErrorCode = errorCode;
		}
	}
}
