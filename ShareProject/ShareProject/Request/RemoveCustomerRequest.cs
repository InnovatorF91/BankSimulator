using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Request
{
	public class RemoveCustomerRequest
	{
		[ExcludeFromCodeCoverage]
		public int Id { get; set; }
		[ExcludeFromCodeCoverage]
		public bool IsDeleted { get; set; }
		[ExcludeFromCodeCoverage]
		public string? DeletedReason { get; set; }
	}
}
