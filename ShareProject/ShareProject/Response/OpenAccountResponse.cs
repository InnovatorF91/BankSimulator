using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Response
{
	/// <summary>
	/// 开户成功的回应。
	/// </summary>
	public class OpenAccountResponse : BaseResponse
	{
		[ExcludeFromCodeCoverage]
		public long AccountId { get; set; }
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
	}
}