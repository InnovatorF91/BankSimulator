using ShareProject.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace ServerProject.Entities
{
    /// <summary>
    /// 客戶模型
    /// </summary>
    [Table("Customers")]
	public class CustomerEntity
    {
        [Key]
        [Column("customer_id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		[ExcludeFromCodeCoverage]
		public int CustomerId { get; set; } // 客戶ID
        [Column("name")]
		[ExcludeFromCodeCoverage]
		public string Name { get; set; } = string.Empty; // 客戶名稱
        [Column("gender")]
		[ExcludeFromCodeCoverage]
		public Gender? Gender { get; set; } // 性別
        [Column("birth_date")]
		[ExcludeFromCodeCoverage]
		public DateTime BirthDate { get; set; } // 出生日期
        [Column("id_type")]
		[ExcludeFromCodeCoverage]
		public IDType? IDType { get; set; } // 身份證明類型
        [Column("id_number")]
		[ExcludeFromCodeCoverage]
		public string? IDNumber { get; set; } = string.Empty; // 身份證號碼
        [Column("address")]
		[ExcludeFromCodeCoverage]
		public string? Address { get; set; } = string.Empty; // 地址
        [Column("phone")]
		[ExcludeFromCodeCoverage]
		public string? Phone { get; set; } = string.Empty; // 電話號碼
        [Column("email")]
		[ExcludeFromCodeCoverage]
		public string? Email { get; set; } = string.Empty; // 電子郵件
        [Column("kyc_status")]
		[ExcludeFromCodeCoverage]
		public KYCStatus? KYCStatus { get; set; } // KYC狀態
        [Column("created_at")]
		[ExcludeFromCodeCoverage]
		public DateTime? CreatedAt { get; set; } // 創建時間
        [Column("updated_at")]
		[ExcludeFromCodeCoverage]
		public DateTime? UpdatedAt { get; set; } // 更新日期
        [Column("deleted_at")]
		[ExcludeFromCodeCoverage]
		public DateTime? DeletedAt { get; set; } // 刪除日期
        [Column("is_deleted")]
		[ExcludeFromCodeCoverage]
		public bool IsDeleted { get; set; } // 是否已刪除
        [Column("deleted_reason")]
		[ExcludeFromCodeCoverage]
		public string? DeletedReason { get; set; } = string.Empty; // 刪除原因
    }
}
