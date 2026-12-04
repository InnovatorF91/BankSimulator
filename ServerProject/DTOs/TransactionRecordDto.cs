using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ServerProject.DTOs
{
	/// <summary>
	/// 单条交易记录Dto
	/// </summary>
	public class TransactionRecordDto
	{
		/// <summary>
		/// 交易ID
		/// </summary>
		[ExcludeFromCodeCoverage]
		public long TransactionId { get; set; }

		/// <summary>
		/// 账户ID
		/// </summary>
		[ExcludeFromCodeCoverage]
		public long AccountId { get; set; }

		/// <summary>
		/// 交易类型
		/// </summary>
		[ExcludeFromCodeCoverage]
		public TransactionType TransactionType { get; set; }

		/// <summary>
		/// 交易金额，始终为正数
		/// </summary>
		[ExcludeFromCodeCoverage]
		public decimal AmountDelta { get; set; }

		/// <summary>
		/// 关联账户ID
		/// </summary>
		[ExcludeFromCodeCoverage]
		public long? RelatedAccount { get; set; }

		/// <summary>
		/// 交易创建时间
		/// </summary>
		[ExcludeFromCodeCoverage]
		public DateTime CreatedAt { get; set; }

		/// <summary>
		/// 交易状态
		/// </summary>
		[ExcludeFromCodeCoverage]
		public TransactionStatus Status { get; set; }

		/// <summary>
		/// 交易组ID
		/// </summary>
		[ExcludeFromCodeCoverage]
		public Guid? GroupId { get; set; }

		/// <summary>
		/// 备注
		/// </summary>
		[ExcludeFromCodeCoverage]
		public string? Note { get; set; }

		/// <summary>
		/// 货币种类
		/// </summary>
		[ExcludeFromCodeCoverage]
		public CurrencyCode Currency { get; set; }

		/// <summary>
		/// 交易前余额
		/// </summary>
		[ExcludeFromCodeCoverage]
		public decimal BalanceBefore { get; set; }

		/// <summary>
		/// 交易后余额
		/// </summary>
		[ExcludeFromCodeCoverage]
		public decimal BalanceAfter { get; set; }
	}
}
