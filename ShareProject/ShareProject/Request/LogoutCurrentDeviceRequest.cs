using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Request
{
	[ExcludeFromCodeCoverage]
	public class LogoutCurrentDeviceRequest
	{
		/// <summary>
		/// 用户ID
		/// </summary>
		public int CustomerId { get; set; }

		/// <summary>
		/// 当前认证类型
		/// </summary>
		public AuthType AuthType { get; set; }

		/// <summary>
		/// Session 模式时使用
		/// </summary>
		public Guid? SessionId { get; set; }

		/// <summary>
		/// JWT 模式时使用
		/// </summary>
		public string? RefreshToken { get; set; }
	}
}
