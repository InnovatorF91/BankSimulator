using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Request
{
	/// <summary>
	/// 發行卡片請求
	/// </summary>
	public class IssueCardRequest
	{
		/// <summary>
		/// 帳戶ID
		/// </summary>
		[ExcludeFromCodeCoverage]
		public long AccountId { get; set; }

		/// <summary>
		/// 卡片類型
		/// </summary>
		[ExcludeFromCodeCoverage]
		public CardType CardType { get; set; }

		/// <summary>
		/// PIN碼
		/// </summary>
		[ExcludeFromCodeCoverage]
		public string PIN { get; set; } = string.Empty;
	}
}
