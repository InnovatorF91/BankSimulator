using ShareProject.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace ServerProject.Entities
{
    /// <summary>
    /// 卡片模型
    /// </summary>
    public class CardEntity
    {
        [Key]
        [Column("card_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		[ExcludeFromCodeCoverage]
		public long CardId { get; set; } // 卡片ID
        [Column("account_id")]
		[ExcludeFromCodeCoverage]
		public long AccountId { get; set; } // 帳戶ID
        [Column("card_number")]
		[ExcludeFromCodeCoverage]
		public string CardNumber { get; set; } = string.Empty; // 卡號
        [Column("expiry_year")]
		[ExcludeFromCodeCoverage]
		public short ExpiryYear { get; set; } // 到期年份
        [Column("expiry_month")]
		[ExcludeFromCodeCoverage]
		public short ExpiryMonth { get; set; } // 到期月份
        [Column("pin_hash")]
		[ExcludeFromCodeCoverage]
		public string PINHash { get; set; } = string.Empty; // PIN碼哈希
        [Column("pin_fail_count")]
		[ExcludeFromCodeCoverage]
		public short PINFailCount { get; set; } // PIN碼失敗次數
        [Column("pin_locked_until")]
		[ExcludeFromCodeCoverage]
		public DateTime? PINLockedUntil { get; set; } // PIN碼鎖定到期時間
        [Column("card_type")]
		[ExcludeFromCodeCoverage]
		public CardType CardType { get; set; } // 卡片類型
        [Column("card_status")]
		[ExcludeFromCodeCoverage]
		public CardStatus Status { get; set; } // 卡片狀態
        [Column("deactivated_at")]
		[ExcludeFromCodeCoverage]
		public DateTime? DeactivatedAt { get; set; } // 卡片停用時間（如果有的話）
        [Column("replaced_by")]
		[ExcludeFromCodeCoverage]
		public long? ReplacedBy { get; set; } // 被替換的卡片ID（如果有的話）
        [Column("create_at")]
		[ExcludeFromCodeCoverage]
		public DateTime CreatedAt { get; set; } // 卡片創建時間
        [Column("update_at")]
		[ExcludeFromCodeCoverage]
		public DateTime UpdatedAt { get; set; } // 卡片更新時間
	}
}
