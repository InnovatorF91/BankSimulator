using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Response
{
	/// <summary>
	/// 换卡成功的回应。
	/// </summary>
	public class ReplaceCardResponse : BaseResponse
	{
		[ExcludeFromCodeCoverage]
		public long OldCardId { get; set; }

		/// <summary>
		/// 新卡片信息
		/// </summary>
		[ExcludeFromCodeCoverage]
		public CardItemResponse Card { get; set; } = new();
	}
}