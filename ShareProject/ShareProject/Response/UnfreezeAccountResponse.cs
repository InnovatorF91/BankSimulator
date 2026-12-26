using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Response
{
	[ExcludeFromCodeCoverage]
	public class UnfreezeAccountResponse : BaseResponse
	{
		public long AccountId { get; set; }
		public AccountStatus Status { get; set; }
		public DateTime UpdateDate { get; set; }
	}
}