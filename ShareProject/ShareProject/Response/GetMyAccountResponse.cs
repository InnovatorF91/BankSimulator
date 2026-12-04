using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Response
{
	/// <summary>
	/// 查询单个账户成功的回应。
	/// </summary>
	public class GetMyAccountResponse : BaseResponse
	{
		[ExcludeFromCodeCoverage]
		public AccountItemResponse Account { get; set; } = new();
	}
}