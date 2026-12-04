using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Request
{
	public class UpdateKycStatusRequest
	{
		[ExcludeFromCodeCoverage]
		public int CustomerId { get; set; }
		[ExcludeFromCodeCoverage]
		public KYCStatus KycStatus { get; set; }
	}
}
