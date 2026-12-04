using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Response
{
	public class BeginEnableTwoFactorResponse : BaseResponse
	{
		[ExcludeFromCodeCoverage]
		public string Secret { get; set; } = string.Empty;
		[ExcludeFromCodeCoverage]
		public DateTime ExpiresAt { get; set; }
		[ExcludeFromCodeCoverage]
		public string OtpauthUri { get; set; } = string.Empty;
	}
}