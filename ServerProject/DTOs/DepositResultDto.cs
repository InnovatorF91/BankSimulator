using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ServerProject.DTOs
{
	/// <summary>
	/// 存款结果Dto
	/// </summary>
	public class DepositResultDto : DtoBase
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
		/// 余额变化
		/// </summary>
		[ExcludeFromCodeCoverage]
		public decimal AmountDelta { get; set; }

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

		/// <summary>
		/// 交易状态
		/// </summary>
		[ExcludeFromCodeCoverage]
		public TransactionStatus Status { get; set; }

		/// <summary>
		/// 货币种类
		/// </summary>
		[ExcludeFromCodeCoverage]
		public CurrencyCode Currency { get; set; }

		/// <summary>
		/// 创建时间
		/// </summary>
		[ExcludeFromCodeCoverage]
		public DateTime CreatedAt { get; set; }

		public static DepositResultDto SuccessDto(long transactionId, long accountId, decimal amountDelta, decimal balanceBefore, decimal balanceAfter, TransactionStatus status, CurrencyCode currency, DateTime createAt)
		{
			var dto = new DepositResultDto()
			{
				TransactionId = transactionId,
				AccountId = accountId,
				AmountDelta = amountDelta,
				BalanceBefore = balanceBefore,
				BalanceAfter = balanceAfter,
				Status = status,
				Currency = currency,
				CreatedAt = createAt
			};
			dto.MarkSuccess();
			return dto;
		}

		public static DepositResultDto Failure(int code, string message)
		{
			var dto = new DepositResultDto();
			dto.MarkFail(code, message);
			return dto;
		}
	}
}
