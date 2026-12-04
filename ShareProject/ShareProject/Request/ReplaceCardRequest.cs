using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Request
{
	/// <summary>
	/// 卡片替換請求
	/// </summary>
	public class ReplaceCardRequest
	{
		/// <summary>
		/// 卡片ID
		/// </summary>
		[ExcludeFromCodeCoverage]
		public long CardId { get; set; }

		/// <summary>
		/// 替換原因
		/// </summary>
		[ExcludeFromCodeCoverage]
		public CardReplaceReason Reason { get; set; }

		/// <summary>
		/// PIN碼
		/// </summary>
		[ExcludeFromCodeCoverage]
		public string PIN { get; set; } = string.Empty;
	}
}
