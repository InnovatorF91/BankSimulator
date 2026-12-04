using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Response
{
	/// <summary>
	/// 发卡成功的回应。
	/// </summary>
	public class IssueCardResponse : BaseResponse
	{
		/// <summary>
		/// 卡片信息
		/// </summary>
		[ExcludeFromCodeCoverage]
		public CardItemResponse Card { get; set; } = new();
	}
}