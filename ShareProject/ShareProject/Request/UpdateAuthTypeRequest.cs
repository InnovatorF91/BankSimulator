using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Request
{
	public class UpdateAuthTypeRequest
	{
		/// <summary>
		/// 用户ID
		/// </summary>
		[ExcludeFromCodeCoverage]
		public int CustomerId { get; set; }

		/// <summary>
		/// 认证类型
		/// </summary>
		[ExcludeFromCodeCoverage]
		public AuthType AuthType { get; set; }
	}
}
