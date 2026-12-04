using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Response
{
	/// <summary>
	/// 卡片信息响应类
	/// </summary>
	public class CardItemResponse
	{
		[ExcludeFromCodeCoverage]
		public long CardId { get; set; }
		[ExcludeFromCodeCoverage]
		public long AccountId { get; set; }
		[ExcludeFromCodeCoverage]
		public string MaskedCardNumber { get; set; } = string.Empty;
		[ExcludeFromCodeCoverage]
		public short ExpiryYear { get; set; }
		[ExcludeFromCodeCoverage]
		public short ExpiryMonth { get; set; }
		[ExcludeFromCodeCoverage]
		public CardType CardType { get; set; }
		[ExcludeFromCodeCoverage]
		public CardStatus Status { get; set; }
	}
}