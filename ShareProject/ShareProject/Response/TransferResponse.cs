using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Response
{
	/// <summary>
	/// 转账结果回应。
	/// </summary>
	public class TransferResponse : BaseResponse
	{
		[ExcludeFromCodeCoverage]
		public Guid GroupId { get; set; }
		[ExcludeFromCodeCoverage]
		public long SourceTransactionId { get; set; }
		[ExcludeFromCodeCoverage]
		public long DestinationTransactionId { get; set; }
		[ExcludeFromCodeCoverage]
		public long SourceAccountId { get; set; }
		[ExcludeFromCodeCoverage]
		public long DestinationAccountId { get; set; }

		/// <summary>
		/// 转账金额，为正数。
		/// </summary>
		[ExcludeFromCodeCoverage]
		public decimal AmountDelta { get; set; }

		[ExcludeFromCodeCoverage]
		public decimal SourceBalanceBefore { get; set; }
		[ExcludeFromCodeCoverage]
		public decimal SourceBalanceAfter { get; set; }
		[ExcludeFromCodeCoverage]
		public TransactionStatus Status { get; set; }
		[ExcludeFromCodeCoverage]
		public CurrencyCode Currency { get; set; }
		[ExcludeFromCodeCoverage]
		public DateTime CreatedAt { get; set; }
	}
}