using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Response
{
	/// <summary>
	/// 当前登录客户的资料回应。
	/// </summary>
	public class GetMyProfileResponse : BaseResponse
	{
		/// <summary>
		/// 客户 ID。
		/// </summary>
		[ExcludeFromCodeCoverage]
		public int CustomerId { get; set; }

		/// <summary>
		/// 客户姓名。
		/// </summary>
		[ExcludeFromCodeCoverage]
		public string Name { get; set; } = string.Empty;

		/// <summary>
		/// 性别。
		/// </summary>
		[ExcludeFromCodeCoverage]
		public Gender? Gender { get; set; }

		/// <summary>
		/// 出生日期。
		/// </summary>
		[ExcludeFromCodeCoverage]
		public DateTime BirthDate { get; set; }

		/// <summary>
		/// 身份证件类型。
		/// </summary>
		[ExcludeFromCodeCoverage]
		public IDType? IDType { get; set; }

		/// <summary>
		/// 身份证件号码。
		/// </summary>
		[ExcludeFromCodeCoverage]
		public string? IDNumber { get; set; }

		/// <summary>
		/// 地址。
		/// </summary>
		[ExcludeFromCodeCoverage]
		public string? Address { get; set; }

		/// <summary>
		/// 电话号码。
		/// </summary>
		[ExcludeFromCodeCoverage]
		public string? Phone { get; set; }

		/// <summary>
		/// 电子邮箱。
		/// </summary>
		[ExcludeFromCodeCoverage]
		public string? Email { get; set; }

		/// <summary>
		/// KYC 审核状态。
		/// </summary>
		[ExcludeFromCodeCoverage]
		public KYCStatus? KYCStatus { get; set; }

		/// <summary>
		/// 客户创建时间。
		/// </summary>
		[ExcludeFromCodeCoverage]
		public DateTime? CreatedAt { get; set; }

		/// <summary>
		/// 客户资料更新时间。
		/// </summary>
		[ExcludeFromCodeCoverage]
		public DateTime? UpdateAt { get; set; }
	}
}