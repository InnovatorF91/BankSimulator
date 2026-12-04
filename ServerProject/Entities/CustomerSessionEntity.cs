using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace ServerProject.Entities
{
	/// <summary>
	/// 客戶會話模型
	/// </summary>
	[Table("CustomerSession")]
	public class CustomerSessionEntity
	{
		[Key]
		[Column("session_id")]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		[ExcludeFromCodeCoverage]
		public Guid SessionId { get; set; } // 會話ID

		[Column("user_id")]
		[ExcludeFromCodeCoverage]
		public int UserId { get; set; } // 使用者ID

		[Column("device")]
		[ExcludeFromCodeCoverage]
		public string Device { get; set; } = string.Empty; // 裝置資訊

		[Column("ip")]
		[ExcludeFromCodeCoverage]
		public string IP { get; set; } = string.Empty; // IP地址

		[Column("created_at")]
		[ExcludeFromCodeCoverage]
		public DateTime CreatedAt { get; set; } // 會話創建時間

		[Column("last_seen_at")]
		[ExcludeFromCodeCoverage]
		public DateTime LastSeenAt { get; set; } // 最後活動時間

		[Column("expired_at")]
		[ExcludeFromCodeCoverage]
		public DateTime ExpiredAt { get; set; } // 會話過期時間

		[Column("is_valid")]
		[ExcludeFromCodeCoverage]
		public bool IsValid { get; set; } // 會話是否有效
	}
}
