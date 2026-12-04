using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ServerProject.Common
{
	public class AccountOperationException : Exception
	{
		[ExcludeFromCodeCoverage]
		public AccountErrorCode ErrorCode { get; }

		public AccountOperationException(
			AccountErrorCode errorCode,
			string message) : base(message)
		{
			ErrorCode = errorCode;
		}
	}
}
