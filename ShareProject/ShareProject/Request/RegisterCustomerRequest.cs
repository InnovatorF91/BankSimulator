using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Request
{
	public class RegisterCustomerRequest
	{
		[ExcludeFromCodeCoverage]
		public string Name { get; set; } = string.Empty; // 客戶
		[ExcludeFromCodeCoverage]
		public Gender Gender { get; set; } // 性別
		[ExcludeFromCodeCoverage]
		public string Address { get; set; } = string.Empty; // 地址
		[ExcludeFromCodeCoverage]
		public DateTime BirthDate { get; set; } // 出生日期
		[ExcludeFromCodeCoverage]
		public short? IDType { get; set; } // 身份證明類型
		[ExcludeFromCodeCoverage]
		public string? IDNumber { get; set; } = string.Empty; // 身份證號碼
		[ExcludeFromCodeCoverage]
		public string? Phone { get; set; } = string.Empty; // 電話號碼
		[ExcludeFromCodeCoverage]
		public string? Email { get; set; } = string.Empty; // 電子郵件
		[ExcludeFromCodeCoverage]
		public KYCStatus KYCStatus { get; set; } // KYC狀態
		[ExcludeFromCodeCoverage]
		public string Password { get; set; } = string.Empty;// 密碼
	}
}
