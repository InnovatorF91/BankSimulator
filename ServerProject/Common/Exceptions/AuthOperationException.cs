using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ServerProject.Common
{
	public class AuthOperationException : Exception
	{
		[ExcludeFromCodeCoverage]
		public AuthErrorCode ErrorCode { get; }

		public AuthOperationException(AuthErrorCode errorCode, string message)
			: base(message)
		{
			ErrorCode = errorCode;
		}
	}
}