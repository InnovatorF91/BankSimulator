using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ServerProject.Common
{
	public class CardOperationException : Exception
	{
		[ExcludeFromCodeCoverage]
		public CardErrorCode ErrorCode { get; }
		public CardOperationException(
			CardErrorCode errorCode,
			string message)
			: base(message)
		{
			ErrorCode = errorCode;
		}
	}
}
