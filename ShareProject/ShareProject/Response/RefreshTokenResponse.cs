using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Response
{
	[ExcludeFromCodeCoverage]
	public class RefreshTokenResponse : BaseResponse
	{
		public string AccessToken { get; set; } = string.Empty;
		public string RefreshToken { get; set; } = string.Empty;
	}
}