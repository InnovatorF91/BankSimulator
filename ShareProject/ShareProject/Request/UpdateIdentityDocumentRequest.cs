using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Request
{
	public class UpdateIdentityDocumentRequest
	{
		[ExcludeFromCodeCoverage]
		public int CustomerId { get; set; }
		[ExcludeFromCodeCoverage]
		public short NewIdType { get; set; }
		[ExcludeFromCodeCoverage]
		public string NewIdNumber { get; set; } = string.Empty;
	}
}
