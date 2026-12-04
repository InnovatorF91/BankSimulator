using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Response
{
	/// <summary>
	/// 回应中的单条交易记录。
	/// </summary>
	public class TransactionRecordResponse
	{
		[ExcludeFromCodeCoverage]
		public long TransactionId { get; set; }
		[ExcludeFromCodeCoverage]
		public long AccountId { get; set; }
		[ExcludeFromCodeCoverage]
		public TransactionType TransactionType { get; set; }
		[ExcludeFromCodeCoverage]
		public decimal AmountDelta { get; set; }
		[ExcludeFromCodeCoverage]
		public long? RelatedAccount { get; set; }
		[ExcludeFromCodeCoverage]
		public DateTime CreatedAt { get; set; }
		[ExcludeFromCodeCoverage]
		public TransactionStatus Status { get; set; }
		[ExcludeFromCodeCoverage]
		public Guid? GroupId { get; set; }
		[ExcludeFromCodeCoverage]
		public string? Note { get; set; }
		[ExcludeFromCodeCoverage]
		public CurrencyCode Currency { get; set; }
		[ExcludeFromCodeCoverage]
		public decimal BalanceBefore { get; set; }
		[ExcludeFromCodeCoverage]
		public decimal BalanceAfter { get; set; }
	}
}