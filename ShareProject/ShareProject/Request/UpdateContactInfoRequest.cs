using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Request
{
	public class UpdateContactInfoRequest
	{
		[ExcludeFromCodeCoverage]
		public int CustomerId { get; set; }
		[ExcludeFromCodeCoverage]
		public string NewAddress { get; set; } = string.Empty;
		[ExcludeFromCodeCoverage]
		public string NewEmail { get; set; } = string.Empty;
		[ExcludeFromCodeCoverage]
		public string NewPhoneNumber { get; set; } = string.Empty;
	}
}
