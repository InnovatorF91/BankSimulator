using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Response
{
	/// <summary>
	/// 账户操作日志条目。
	/// </summary>
	public class AccountOperationLogItemResponse
	{
		[ExcludeFromCodeCoverage]
		public long OperationLogId { get; set; }
		[ExcludeFromCodeCoverage]
		public long AccountId { get; set; }
		[ExcludeFromCodeCoverage]
		public int CustomerId { get; set; }
		[ExcludeFromCodeCoverage]
		public AccountOperationType OperationType { get; set; }
		[ExcludeFromCodeCoverage]
		public AccountStatus? OldStatus { get; set; }
		[ExcludeFromCodeCoverage]
		public AccountStatus? NewStatus { get; set; }
		[ExcludeFromCodeCoverage]
		public string? Reason { get; set; }
		[ExcludeFromCodeCoverage]
		public int? OperatedBy { get; set; }
		[ExcludeFromCodeCoverage]
		public DateTime OperatedAt { get; set; }
	}
}