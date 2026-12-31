using ShareProject.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace ServerProject.Entities
{
	/// <summary>
	/// 交易模型
	/// </summary>
	[Table("Transactions")]
	[ExcludeFromCodeCoverage]
	public class TransactionEntity
    {
        [Key]
        [Column("transaction_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public long TransactionId { get; set; } // 交易ID
        [Column("account_id")]
		public long AccountId { get; set; } // 帳戶ID
        [Column("transaction_type")]
        public TransactionType TransactionType { get; set; } // 交易類型
        [Column("amount_delta")]
		public decimal AmountDelta { get; set; } // 金額變化（正數表示存款，負數表示取款）
        [Column("related_account")]
		public long? RelatedAccount { get; set; } // 相關帳戶ID（如果有的話，例如轉帳交易）
        [Column("create_at")]
		public DateTime CreateAt { get; set; } // 交易創建時間
        [Column("status")]
		public TransactionStatus Status { get; set; } // 交易狀態
        [Column("group_id")]
		public Guid? GroupId { get; set; } // 群組ID（如果有的話，例如批量交易）
        [Column("note")]
		public string? Note { get; set; } // 交易備註
		[Column("currency")]
		public string Currency { get; set; } = string.Empty; // 货币类型
		[Column("balance_before")]
		public decimal BalanceBefore { get; set; } // 交易前余额
		[Column("balance_after")]
		public decimal BalanceAfter { get; set; } // 交易后余额
	}
}
