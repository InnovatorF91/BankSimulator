using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Request
{
	[ExcludeFromCodeCoverage]
	public class UpdateIdentityDocumentRequest
	{
		public int CustomerId { get; set; }
		public short NewIdType { get; set; }
		public string NewIdNumber { get; set; } = string.Empty;
	}
}
