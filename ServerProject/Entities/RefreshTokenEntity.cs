using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace ServerProject.Entities
{
	[Table("RefreshToken")]
	public class RefreshTokenEntity
	{
		[Key]
		[Column("token_id")]
		[DatabaseGenerated(DatabaseGeneratedOption.None)]
		[ExcludeFromCodeCoverage]
		public Guid TokenId { get; set; } // 令牌ID

		[Key]
		[Column("user_id")]
		[ExcludeFromCodeCoverage]
		public int UserId { get; set; } // 使用者ID

		[Key]
		[Column("token_hash")]
		[ExcludeFromCodeCoverage]
		public string TokenHash { get; set; } = string.Empty; // 令牌哈希值

		[Key]
		[Column("issued_at")]
		[ExcludeFromCodeCoverage]
		public DateTime IssuedAt { get; set; } // 發行時間

		[Key]
		[Column("expires_at")]
		[ExcludeFromCodeCoverage]
		public DateTime ExpiresAt { get; set; } // 過期時間

		[Key]
		[Column("revoked_at")]
		[ExcludeFromCodeCoverage]
		public DateTime? RevokedAt { get; set; } // 撤銷時間

		[Key]
		[Column("meta_device")]
		[ExcludeFromCodeCoverage]
		public string MetaDevice { get; set; } = string.Empty; // 裝置資訊

		[Key]
		[Column("meta_ip")]
		[ExcludeFromCodeCoverage]
		public string MetaIP { get; set; } = string.Empty; // IP地址

		[Key]
		[Column("token_version")]
		[ExcludeFromCodeCoverage]
		public int TokenVersion { get; set; } // 令牌版本
	}
}
