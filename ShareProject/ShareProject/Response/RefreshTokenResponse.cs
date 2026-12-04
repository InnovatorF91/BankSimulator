using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Response
{
	public class RefreshTokenResponse : BaseResponse
	{
		[ExcludeFromCodeCoverage]
		public string AccessToken { get; set; } = string.Empty;
		[ExcludeFromCodeCoverage]
		public string RefreshToken { get; set; } = string.Empty;
	}
}