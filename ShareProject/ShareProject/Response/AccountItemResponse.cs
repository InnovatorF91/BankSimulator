using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Response
{
	/// <summary>
	/// 銀行帳戶項目回應模型
	/// </summary>
	public class AccountItemResponse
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
		[ExcludeFromCodeCoverage]
		public DateTime? CloseDate { get; set; }
		[ExcludeFromCodeCoverage]
		public DateTime UpdateDate { get; set; }
	}
}