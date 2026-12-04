using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Request
{
	/// <summary>
	/// 取款请求
	/// </summary>
	public class WithdrawRequest
	{
		/// <summary>
		/// 账户ID
		/// </summary>
		[ExcludeFromCodeCoverage]
		public long AccountId { get; set; }

		/// <summary>
		/// 取款金额，必须为正数
		/// </summary>
		[ExcludeFromCodeCoverage]
		public decimal AmountDelta { get; set; }

		/// <summary>
		/// 交易備註
		/// </summary>
		[ExcludeFromCodeCoverage]
		public string? Note { get; set; }
	}
}
