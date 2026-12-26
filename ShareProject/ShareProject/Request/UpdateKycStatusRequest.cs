using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Request
{
	[ExcludeFromCodeCoverage]
	public class UpdateKycStatusRequest
	{
		public int CustomerId { get; set; }
		public KYCStatus KycStatus { get; set; }
	}
}
