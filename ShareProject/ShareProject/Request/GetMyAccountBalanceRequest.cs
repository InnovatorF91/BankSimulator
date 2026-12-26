using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Request
{
	/// <summary>
	/// 获取我的账户余额请求
	/// </summary>
	[ExcludeFromCodeCoverage]
	public class GetMyAccountBalanceRequest
	{
		/// <summary>
		/// 账户ID
		/// </summary>
		public long AccountId { get; set; }
	}
}
