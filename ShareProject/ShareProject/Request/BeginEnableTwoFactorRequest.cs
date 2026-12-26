using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Request
{
	[ExcludeFromCodeCoverage]
	public class BeginEnableTwoFactorRequest
	{
		public int CustomerId { get; set; }
	}
}
