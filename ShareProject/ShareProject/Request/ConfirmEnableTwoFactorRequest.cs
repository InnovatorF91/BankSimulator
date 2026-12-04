using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Request
{
	public class ConfirmEnableTwoFactorRequest
	{
		[ExcludeFromCodeCoverage]
		public int CustomerId { get; set; }// 客戶ID

		[ExcludeFromCodeCoverage]
		public string TwoFactorCode { get; set; } = string.Empty; // 二步驗證碼
	}
}
