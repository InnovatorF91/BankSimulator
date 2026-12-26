using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Request
{
	/// <summary>
	/// 封鎖卡片請求資料傳輸物件
	/// </summary>
	[ExcludeFromCodeCoverage]
	public class BlockCardRequest
	{
		/// <summary>
		/// 卡片ID
		/// </summary>
		public long CardId { get; set; }
	}
}
