using ShareProject.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace ServerProject.Entities
{
    /// <summary>
    /// 交易模型
    /// </summary>
    public class TransactionEntity
    {
        [Key]
        [Column("transaction_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		[ExcludeFromCodeCoverage]
		public long TransactionId { get; set; } // 交易ID
        [Column("account_id")]
		[ExcludeFromCodeCoverage]
		public long AccountId { get; set; } // 帳戶ID
        [Column("transaction_type")]
        [ExcludeFromCodeCoverage]
        public TransactionType TransactionType { get; set; } // 交易類型
        [Column("amount_delta")]
		[ExcludeFromCodeCoverage]
		public decimal AmountDelta { get; set; } // 金額變化（正數表示存款，負數表示取款）
        [Column("related_account")]
		[ExcludeFromCodeCoverage]
		public long? RelatedAccount { get; set; } // 相關帳戶ID（如果有的話，例如轉帳交易）
        [Column("create_at")]
		[ExcludeFromCodeCoverage]
		public DateTime CreateAt { get; set; } // 交易創建時間
        [Column("status")]
		[ExcludeFromCodeCoverage]
		public TransactionStatus Status { get; set; } // 交易狀態
        [Column("group_id")]
		[ExcludeFromCodeCoverage]
		public Guid? GroupId { get; set; } // 群組ID（如果有的話，例如批量交易）
        [Column("note")]
		[ExcludeFromCodeCoverage]
		public string? Note { get; set; } // 交易備註
		[Column("currency")]
		[ExcludeFromCodeCoverage]
		public string Currency { get; set; } = string.Empty; // 货币类型
		[Column("balance_before")]
		[ExcludeFromCodeCoverage]
		public decimal BalanceBefore { get; set; } // 交易前余额
		[Column("balance_after")]
		[ExcludeFromCodeCoverage]
		public decimal BalanceAfter { get; set; } // 交易后余额
	}
}
