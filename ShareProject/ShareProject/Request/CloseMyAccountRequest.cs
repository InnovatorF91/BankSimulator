using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Request
{
	/// <summary>
	/// 关闭我的账户请求
	/// </summary>
	public class CloseMyAccountRequest
	{
		/// <summary>
		/// 账户ID
		/// </summary>
		[ExcludeFromCodeCoverage]
		public long AccountId { get; set; }
	}
}
