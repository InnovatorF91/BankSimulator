using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Request
{
	public class DisableTwoFactorRequest
	{
		/// <summary>
		/// 用户ID
		/// </summary>
		[ExcludeFromCodeCoverage]
		public int CustomerId { get; set; }

		/// <summary>
		/// 当前双重认证验证码
		/// </summary>
		[ExcludeFromCodeCoverage]
		public string TwoFactorCode { get; set; } = string.Empty;
	}
}
