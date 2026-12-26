using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Request
{
	[ExcludeFromCodeCoverage]
	public class RefreshTokenRequest
	{
		public string RefreshToken { get; set; } = string.Empty;
	}
}
