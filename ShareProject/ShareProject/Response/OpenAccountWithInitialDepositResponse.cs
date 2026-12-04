using ShareProject.Common;
using System.Diagnostics.CodeAnalysis;

namespace ShareProject.Response
{
	/// <summary>
	/// 开户并完成首存的回应。
	/// </summary>
	public class OpenAccountWithInitialDepositResponse : OpenAccountResponse
	{
		[ExcludeFromCodeCoverage]
		public long InitialDepositTransactionId { get; set; }
		[ExcludeFromCodeCoverage]
		public decimal InitialDepositAmount { get; set; }
		[ExcludeFromCodeCoverage]
		public TransactionStatus TransactionStatus { get; set; }
		[ExcludeFromCodeCoverage]
		public DateTime TransactionTime { get; set; }
	}
}