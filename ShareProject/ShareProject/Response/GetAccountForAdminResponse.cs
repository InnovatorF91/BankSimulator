using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Response
{
	/// <summary>
	/// 管理员查询指定账户的响应。
	/// </summary>
	public class GetAccountForAdminResponse : BaseResponse
	{
		[ExcludeFromCodeCoverage]
		public long AccountId { get; set; }
		[ExcludeFromCodeCoverage]
		public int CustomerId { get; set; }
		[ExcludeFromCodeCoverage]
		public AccountType AccountType { get; set; }
		[ExcludeFromCodeCoverage]
		public decimal Balance { get; set; }
		[ExcludeFromCodeCoverage]
		public CurrencyCode Currency { get; set; }
		[ExcludeFromCodeCoverage]
		public AccountStatus Status { get; set; }
		[ExcludeFromCodeCoverage]
		public DateTime OpenDate { get; set; }
		[ExcludeFromCodeCoverage]
		public DateTime? CloseDate { get; set; }
		[ExcludeFromCodeCoverage]
		public DateTime UpdateDate { get; set; }
	}
}