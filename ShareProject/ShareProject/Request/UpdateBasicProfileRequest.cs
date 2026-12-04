using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Request
{
	public class UpdateBasicProfileRequest
	{
		[ExcludeFromCodeCoverage]
		public int Id { get; set; } // 客戶ID
		[ExcludeFromCodeCoverage]
		public string NewName { get; set; } = string.Empty; // 客戶
		[ExcludeFromCodeCoverage]
		public Gender Transgender { get; set; } // 性別
		[ExcludeFromCodeCoverage]
		public DateTime NewBirthDate { get; set; } // 出生日期
	}
}
