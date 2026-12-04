using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Request
{
	public class LogoutCurrentDeviceRequest
	{
		/// <summary>
		/// 用户ID
		/// </summary>
		[ExcludeFromCodeCoverage]
		public int CustomerId { get; set; }

		/// <summary>
		/// 当前认证类型
		/// </summary>
		[ExcludeFromCodeCoverage]
		public AuthType AuthType { get; set; }

		/// <summary>
		/// Session 模式时使用
		/// </summary>
		[ExcludeFromCodeCoverage]
		public Guid? SessionId { get; set; }

		/// <summary>
		/// JWT 模式时使用
		/// </summary>
		[ExcludeFromCodeCoverage]
		public string? RefreshToken { get; set; }
	}
}
