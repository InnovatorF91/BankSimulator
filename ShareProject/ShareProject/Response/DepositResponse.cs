using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Response
{
	/// <summary>
	/// 存款结果回应。
	/// </summary>
	public class DepositResponse : BaseResponse
	{
		[ExcludeFromCodeCoverage]
		public long TransactionId { get; set; }
		[ExcludeFromCodeCoverage]
		public long AccountId { get; set; }
		[ExcludeFromCodeCoverage]
		public decimal AmountDelta { get; set; }
		[ExcludeFromCodeCoverage]
		public decimal BalanceBefore { get; set; }
		[ExcludeFromCodeCoverage]
		public decimal BalanceAfter { get; set; }
		[ExcludeFromCodeCoverage]
		public TransactionStatus Status { get; set; }
		[ExcludeFromCodeCoverage]
		public CurrencyCode Currency { get; set; }
		[ExcludeFromCodeCoverage]
		public DateTime CreatedAt { get; set; }
	}
}