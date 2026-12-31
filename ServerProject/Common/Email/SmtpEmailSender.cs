using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace ServerProject.Common
{
	public class SmtpEmailSender : IEmailSender
	{
		private readonly SmtpOption _smtpOption;
		private readonly Func<ISmtpClient> _smtpClientFactory;
		private readonly ILogger<SmtpEmailSender> _logger;

		public SmtpEmailSender(
			IOptions<SmtpOption> smtpOption,
			Func<ISmtpClient> smtpClientFactory,
			ILogger<SmtpEmailSender> logger)
		{
			ArgumentNullException.ThrowIfNull(smtpOption);
			ArgumentNullException.ThrowIfNull(smtpClientFactory);
			ArgumentNullException.ThrowIfNull(logger);

			_smtpOption = smtpOption.Value;
			_smtpClientFactory = smtpClientFactory;
			_logger = logger;
		}

		public async Task SendResetPasswordEmailAsync(
			string toEmail,
			string resetToken,
			DateTime expiresAt)
		{
			var message = new MimeMessage();

			// 发件人
			message.From.Add(
				new MailboxAddress(
					_smtpOption.FromName,
					_smtpOption.FromEmail));

			// 收件人
			message.To.Add(MailboxAddress.Parse(toEmail));

			// 标题
			message.Subject = "BankSimulator - Password Reset";

			// 正文
			var bodyBuilder = new BodyBuilder
			{
				TextBody =
				$@"You requested to reset your password.

                Reset Token:
                {resetToken}

                This token will expire at:
                {expiresAt:yyyy-MM-dd HH:mm:ss}

                If you did not request this, please ignore this email."
			};

			message.Body = bodyBuilder.ToMessageBody();

			// 创建独立的 SMTP 客户端
			var client = _smtpClientFactory();

			try
			{
				// 根据配置选择 SMTP 连接加密方式
				var secureSocketOption = _smtpOption.EnableSsl
					? _smtpOption.Port == 465
						? SecureSocketOptions.SslOnConnect
						: SecureSocketOptions.StartTls
					: SecureSocketOptions.None;

				// 建立 SMTP 连接
				await client.ConnectAsync(
					_smtpOption.Host,
					_smtpOption.Port,
					secureSocketOption);

				// 根据配置进行 SMTP 认证
				if (!string.IsNullOrWhiteSpace(_smtpOption.UserName))
				{
					await client.AuthenticateAsync(
						_smtpOption.UserName,
						_smtpOption.Password);
				}

				// 发送电子邮件
				await client.SendAsync(message);
			}
			finally
			{
				await CleanupClientAsync(client);
			}
		}

		/// <summary>
		/// 断开 SMTP 连接并释放客户端资源。
		/// 后处理异常不得影响原始邮件发送结果。
		/// </summary>
		private async Task CleanupClientAsync(ISmtpClient client)
		{
			try
			{
				if (client.IsConnected)
				{
					await client.DisconnectAsync(true);
				}
			}
			catch (Exception ex)
			{
				LogCleanupFailure(ex, "Disconnect");
			}

			try
			{
				client.Dispose();
			}
			catch (Exception ex)
			{
				LogCleanupFailure(ex, "Dispose");
			}
		}

		/// <summary>
		/// 记录 SMTP 客户端资源释放异常。
		/// 日志记录异常不得覆盖原始处理结果。
		/// </summary>
		private void LogCleanupFailure(
			Exception exception,
			string operation)
		{
			try
			{
				_logger.LogWarning(
					"SMTP client cleanup failed. " +
					"Operation={Operation}, " +
					"ExceptionType={ExceptionType}",
					operation,
					exception.GetType().Name);
			}
			catch (Exception)
			{
				// 防止日志记录异常覆盖原始处理结果。
			}
		}
	}
}