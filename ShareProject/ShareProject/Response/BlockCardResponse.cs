using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Response
{
	/// <summary>
	/// 阻止卡片响应类
	/// </summary>
	public class BlockCardResponse : BaseResponse
	{
		[ExcludeFromCodeCoverage]
		public long CardId { get; set; }

		[ExcludeFromCodeCoverage]
		public CardStatus Status { get; set; }
	}
}