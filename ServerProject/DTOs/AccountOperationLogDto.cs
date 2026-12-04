using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ServerProject.DTOs
{
	/// <summary>
	/// 操作日志DTO
	/// </summary>
	public class AccountOperationLogDto
	{
		/// <summary>
		/// 操作日志ID
		/// </summary>
		[ExcludeFromCodeCoverage]
		public long OperationLogId { get; set; }

		/// <summary>
		/// 账户ID
		/// </summary>
		[ExcludeFromCodeCoverage]
		public long AccountId { get; set; }

		/// <summary>
		/// 客户ID
		/// </summary>
		[ExcludeFromCodeCoverage]
		public int CustomerId { get; set; }

		/// <summary>
		/// 操作类型
		/// </summary>
		[ExcludeFromCodeCoverage]
		public AccountOperationType OperationType { get; set; }

		/// <summary>
		/// 旧的状态
		/// </summary>
		[ExcludeFromCodeCoverage]
		public AccountStatus? OldStatus { get; set; }

		/// <summary>
		/// 新的状态
		/// </summary>
		[ExcludeFromCodeCoverage]
		public AccountStatus? NewStatus { get; set; }

		/// <summary>
		/// 操作理由
		/// </summary>
		[ExcludeFromCodeCoverage]
		public string? Reason { get; set; }

		/// <summary>
		/// 操作员编号
		/// </summary>
		[ExcludeFromCodeCoverage]
		public int? OperatedBy { get; set; }

		/// <summary>
		/// 操作时间
		/// </summary>
		[ExcludeFromCodeCoverage]
		public DateTime OperatedAt { get; set; }
	}
}
