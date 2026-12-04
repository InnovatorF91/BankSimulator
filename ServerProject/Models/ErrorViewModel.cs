using System.Diagnostics.CodeAnalysis;

namespace ServerProject.Models
{
    public class ErrorViewModel
    {
		[ExcludeFromCodeCoverage]
		public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
