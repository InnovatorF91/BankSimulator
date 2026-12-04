using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Response
{
	/// <summary>
	/// 当前客户交易记录查询回应。
	/// </summary>
	public class GetMyTransactionsResponse : BaseResponse
	{
		[ExcludeFromCodeCoverage]
		public List<TransactionRecordResponse> Transactions { get; set; }
			= new();
	}
}