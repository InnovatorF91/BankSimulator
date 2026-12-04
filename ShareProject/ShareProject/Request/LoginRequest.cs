using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Request
{
	public class LoginRequest
	{
		/// <summary>
		/// 登錄ID
		/// </summary>
		[ExcludeFromCodeCoverage]
		public string LoginId { get; set; } = string.Empty;
		/// <summary>
		/// 密碼
		/// </summary>
		[ExcludeFromCodeCoverage]
		public string Password { get; set; } = string.Empty;
		/// <summary>
		/// 雙因素驗證碼
		/// </summary>
		[ExcludeFromCodeCoverage]
		public string? TwoFactorCode { get; set; }
		/// <summary>
		/// 認證類型
		/// </summary>
		[ExcludeFromCodeCoverage]
		public AuthType Type { get; set; }
		/// <summary>
		/// 設備資訊
		/// </summary>
		[ExcludeFromCodeCoverage]
		public string? Device { get; set; }
		/// <summary>
		/// IP地址
		/// </summary>
		[ExcludeFromCodeCoverage]
		public string? Ip { get; set; }
	}
}
