using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ServerProject.DTOs
{
	/// <summary>
	/// 卡片資料傳輸物件
	/// </summary>
	public class CardDto
	{
		/// <summary>
		/// 卡片ID
		/// </summary>
		[ExcludeFromCodeCoverage]
		public long CardId { get; set; }

		/// <summary>
		/// 帳戶ID
		/// </summary>
		[ExcludeFromCodeCoverage]
		public long AccountId { get; set; }

		/// <summary>
		/// 卡片號碼（已遮蔽）
		/// </summary>
		[ExcludeFromCodeCoverage]
		public string MaskedCardNumber { get; set; } = string.Empty;

		/// <summary>
		/// 卡片到期年份
		/// </summary>
		[ExcludeFromCodeCoverage]
		public short ExpiryYear { get; set; }

		/// <summary>
		/// 卡片到期月份
		/// </summary>
		[ExcludeFromCodeCoverage]
		public short ExpiryMonth { get; set; }

		/// <summary>
		/// 卡片類型
		/// </summary>
		[ExcludeFromCodeCoverage]
		public CardType CardType { get; set; }

		/// <summary>
		/// 卡片狀態
		/// </summary>
		[ExcludeFromCodeCoverage]
		public CardStatus Status { get; set; }
	}
}
