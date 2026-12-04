using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Request
{
	public class BeginEnableTwoFactorRequest
	{
		[ExcludeFromCodeCoverage]
		public int CustomerId { get; set; }
	}
}
