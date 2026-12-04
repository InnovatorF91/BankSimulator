using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Request
{
	public class RefreshTokenRequest
	{
		[ExcludeFromCodeCoverage]
		public string RefreshToken { get; set; } = string.Empty;
	}
}
