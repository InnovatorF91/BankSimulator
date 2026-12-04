using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Response
{
	/// <summary>
	/// 关闭账户成功的回应。
	/// </summary>
	public class CloseMyAccountResponse : BaseResponse
	{
		[ExcludeFromCodeCoverage]
		public long AccountId { get; set; }
		[ExcludeFromCodeCoverage]
		public AccountStatus Status { get; set; }
		[ExcludeFromCodeCoverage]
		public DateTime CloseDate { get; set; }
		[ExcludeFromCodeCoverage]
		public DateTime UpdateDate { get; set; }
	}
}