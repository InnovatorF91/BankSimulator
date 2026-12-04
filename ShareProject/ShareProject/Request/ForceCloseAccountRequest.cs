using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Request
{
	public class ForceCloseAccountRequest
	{
		/// <summary>
		/// 账户ID
		/// </summary>
		[ExcludeFromCodeCoverage]
		public long AccountId { get; set; }

		/// <summary>
		/// 强制关闭理由
		/// </summary>
		[ExcludeFromCodeCoverage]
		public string? Reason { get; set; }
	}
}
