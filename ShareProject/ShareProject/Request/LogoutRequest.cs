using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Request
{
	public class LogoutRequest
	{
		[ExcludeFromCodeCoverage]
		public int CustomerId { get; set; } // 客戶ID
	}
}
