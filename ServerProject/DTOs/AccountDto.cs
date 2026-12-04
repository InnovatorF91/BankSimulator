using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ServerProject.DTOs
{
	public class AccountDto
	{
		/// <summary>
		/// 帳戶ID
		/// </summary>
		[ExcludeFromCodeCoverage]
		public long AccountId { get; set; }

		/// <summary>
		/// 账户類型
		/// </summary>
		[ExcludeFromCodeCoverage]
		public AccountType AccountType { get; set; }

		/// <summary>
		/// 帳戶餘額
		/// </summary>
		[ExcludeFromCodeCoverage]
		public decimal Balance { get; set; }

		/// <summary>
		/// 帳戶貨幣
		/// </summary>
		[ExcludeFromCodeCoverage]
		public CurrencyCode Currency { get; set; }

		/// <summary>
		/// 帳戶狀態
		/// </summary>
		[ExcludeFromCodeCoverage]
		public AccountStatus Status { get; set; }

		/// <summary>
		/// 開戶日期
		/// </summary>
		[ExcludeFromCodeCoverage]
		public DateTime OpenDate { get; set; }

		/// <summary>
		/// 關戶日期
		/// </summary>
		[ExcludeFromCodeCoverage]
		public DateTime? CloseDate { get; set; }

		/// <summary>
		/// 最後更新日期
		/// </summary>
		[ExcludeFromCodeCoverage]
		public DateTime UpdateDate { get; set; }
	}
}
