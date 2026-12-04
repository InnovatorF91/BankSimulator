using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Response
{
	public class ForceCloseAccountResponse : BaseResponse
	{
		[ExcludeFromCodeCoverage]
		public long AccountId { get; set; }
		[ExcludeFromCodeCoverage]
		public AccountStatus Status { get; set; }
		[ExcludeFromCodeCoverage]
		public DateTime CloseDate { get; set; }
		[ExcludeFromCodeCoverage]
		public DateTime UpdateDate { get; set; }
	}
}