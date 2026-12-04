using ShareProject.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace ServerProject.Entities
{
	/// <summary>
	/// 帳戶模型
	/// </summary>
	[Table("Accounts")]
	public class AccountEntity
	{
		/// <summary>
		/// 帳戶ID
		/// </summary>
		[Key]
		[Column("account_id")]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		[ExcludeFromCodeCoverage]
		public long AccountId { get; set; }

		/// <summary>
		/// 客戶ID
		/// </summary>
		[Column("customer_id")]
		[ExcludeFromCodeCoverage]
		public int CustomerId { get; set; }

		/// <summary>
		/// 帳戶類型
		/// </summary>
		[Column("account_type")]
		[ExcludeFromCodeCoverage]
		public AccountType AccountType { get; set; }

		/// <summary>
		/// 帳戶餘額
		/// </summary>
		[Column("balance")]
		[ExcludeFromCodeCoverage]
		public decimal Balance { get; set; }

		/// <summary>
		/// 帳戶貨幣
		/// </summary>
		[Column("currency")]
		[StringLength(3)]
		[ExcludeFromCodeCoverage]
		public string Currency { get; set; } = string.Empty;

		/// <summary>
		/// 帳戶狀態
		/// </summary>
		[Column("status")]
		[ExcludeFromCodeCoverage]
		public AccountStatus Status { get; set; }

		/// <summary>
		/// 開戶日期
		/// </summary>
		[Column("open_date")]
		[ExcludeFromCodeCoverage]
		public DateTime OpenDate { get; set; }

		/// <summary>
		/// 關戶日期
		/// </summary>
		[Column("close_date")]
		[ExcludeFromCodeCoverage]
		public DateTime? CloseDate { get; set; }

		/// <summary>
		/// 更新日期
		/// </summary>
		[Column("update_date")]
		[ExcludeFromCodeCoverage]
		public DateTime UpdateDate { get; set; }
	}
}
