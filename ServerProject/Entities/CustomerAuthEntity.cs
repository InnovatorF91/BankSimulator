using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace ServerProject.Entities
{
    [Table("CustomerAuth")]
	public class CustomerAuthEntity
    {
        [Key]
        [Column("customer_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
		[ExcludeFromCodeCoverage]
		public int CustomerId { get; set; } // 客戶ID
        [Column("login_id")]
		[ExcludeFromCodeCoverage]
		public string LoginId { get; set; } = string.Empty; // 登錄ID
        [Column("password_hash")]
		[ExcludeFromCodeCoverage]
		public string PasswordHash { get; set; } = string.Empty; // 密碼哈希
        [Column("created_at")]
		[ExcludeFromCodeCoverage]
		public DateTime? CreatedAt { get; set; } // 創建時間
        [Column("updated_at")]
		[ExcludeFromCodeCoverage]
		public DateTime? UpdatedAt { get; set; } // 更新時間
        [Column("deleted_at")]
		[ExcludeFromCodeCoverage]
		public DateTime? DeletedAt { get; set; } // 刪除時間
        [Column("is_deleted")]
		[ExcludeFromCodeCoverage]
		public bool IsDeleted { get; set; } // 是否已刪除
        [Column("two_factor_secret")]
		[ExcludeFromCodeCoverage]
		public string? TwoFactorSecret { get; set; } = string.Empty; // 雙因素認證密鑰
        [Column("failed_count")]
		[ExcludeFromCodeCoverage]
		public int FailedCount { get; set; } // 登錄失敗次數
        [Column("locked_until")]
		[ExcludeFromCodeCoverage]
		public DateTime? LockedUntil { get; set; } // 鎖定到期時間
        [Column("token_version")]
		[ExcludeFromCodeCoverage]
		public int TokenVersion { get; set; } // 令牌版本
        [Column("auth_type")]
		[ExcludeFromCodeCoverage]
		public short AuthType { get; set; } // 認證類型
        [Column("two_factor_status")]
		[ExcludeFromCodeCoverage]
		public short TwoFactorStatus { get; set; } // 雙因素認證狀態
        [Column("two_factor_pending_expires_at")]
		[ExcludeFromCodeCoverage]
		public DateTime? TwoFactorPendingExpiresAt { get; set; } // 雙因素認證待處理過期時間
        [Column("two_factor_enabled_at")]
		[ExcludeFromCodeCoverage]
		public DateTime? TwoFactorEnabledAt { get; set; } // 雙因素認證啟用時間
		[Column("is_admin")]
		[ExcludeFromCodeCoverage]
		public bool IsAdmin { get; set; } // 是否為管理員
	}
}
