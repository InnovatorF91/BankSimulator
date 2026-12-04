using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Response
{
	/// <summary>
	/// 管理员查询指定客户账户列表的响应。
	/// </summary>
	public class GetCustomerAccountsResponse : BaseResponse
	{
		[ExcludeFromCodeCoverage]
		public int CustomerId { get; set; }
		[ExcludeFromCodeCoverage]
		public List<AccountItemResponse> Accounts { get; set; } = new();
	}
}