using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Request
{
	public class TouchSessionRequest
	{
		[ExcludeFromCodeCoverage]
		public Guid SessionId { get; set; }
	}
}
