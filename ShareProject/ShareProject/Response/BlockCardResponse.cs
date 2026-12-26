using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Response
{
	/// <summary>
	/// 阻止卡片响应类
	/// </summary>
	[ExcludeFromCodeCoverage]
	public class BlockCardResponse : BaseResponse
	{
		public long CardId { get; set; }

		public CardStatus Status { get; set; }
	}
}