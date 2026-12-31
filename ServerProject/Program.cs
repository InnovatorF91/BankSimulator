using Dapper;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Mvc;
using ServerProject.Common;
using ServerProject.Middlewares;
using ServerProject.Repositories;
using ServerProject.Services;
using ShareProject.Common;
using ShareProject.Response;

namespace ServerProject
{
	internal class Program
	{
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			// Dapper 的預設映射規則是將資料庫欄位名稱與物件屬性名稱進行匹配。
			DefaultTypeMap.MatchNamesWithUnderscores = true;

			// MVC（含 Views）與 API
			builder.Services.AddControllersWithViews().ConfigureApiBehaviorOptions(options =>
			{
				options.InvalidModelStateResponseFactory = context =>
				{
					var response = new ErrorResponse
					{
						Success = false,
						Code = (int)CommonErrorCode.InvalidRequest,
						Message = "The request body or one or more fields are invalid."
					};
					return new BadRequestObjectResult(response);
				};
			});

			// 1) Infrastructure
			builder.Services.AddSingleton<IConnectionFactory, ConnectionFactory>();
			builder.Services.AddScoped<IDataAccess>(sp =>
			{
				var factory = sp.GetRequiredService<IConnectionFactory>();
				var logger = sp.GetRequiredService<ILogger<DataAccess>>();

				return new DataAccess(
					factory.GetConnection(),
					logger,
					useTransaction: false);
			});
			builder.Services.AddSingleton<ITimeProvider, SystemClock>();
			builder.Services.AddSingleton<HashOption>();
			builder.Services.AddSingleton<ICryptoRepository, CryptoRepository>(); ;
			builder.Services.AddSingleton<ISessionOption, SessionOption>();
			builder.Services.AddSingleton<ITwoFactorOption, TwoFactorOption>();
			builder.Services.AddSingleton<IPasswordValidator, PasswordValidator>();
			builder.Services.AddSingleton<ICardNumberGenerator, CardNumberGenerator>();
			builder.Services.AddSingleton<IJwtProvider>(services =>
			{
				var configuration = services.GetRequiredService<IConfiguration>();
				var secret = configuration["Jwt:Secret"];

				if (string.IsNullOrWhiteSpace(secret))
				{
					throw new InvalidOperationException("Jwt:Secret is not configured.");
				}

				return new JwtProvider(
					secret,
					services.GetRequiredService<ICryptoRepository>(),
					services.GetRequiredService<ITimeProvider>());
			});

			// SMTP 配置
			builder.Services.Configure<SmtpOption>(
				builder.Configuration.GetSection("SmtpOption"));

			// SMTP 客户端工厂
			builder.Services.AddSingleton<Func<ISmtpClient>>(
				_ => () => new SmtpClient());

			// 电子邮件发送服务
			builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();

			// 2) Domain Repositories
			builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();

			builder.Services.AddScoped<CustomerAuthRepository>();
			builder.Services.AddScoped<ICustomerAuthRepository>(sp => sp.GetRequiredService<CustomerAuthRepository>());
			builder.Services.AddScoped<ICustomerSessionRepository>(sp => sp.GetRequiredService<CustomerAuthRepository>());
			builder.Services.AddScoped<IRefreshTokenRepository>(sp => sp.GetRequiredService<CustomerAuthRepository>());
			builder.Services.AddScoped<IPasswordResetTokenRepository>(sp => sp.GetRequiredService<CustomerAuthRepository>());

			builder.Services.AddScoped<IAccountRepository, AccountRepository>();
			builder.Services.AddScoped<ICardRepository, CardRepository>();
			builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();

			// 3) Business Service
			builder.Services.AddScoped<ICustomerService, CustomerService>();
			builder.Services.AddScoped<IAccountService, AccountService>();
			builder.Services.AddScoped<IAccountAdminService, AccountAdminService>();
			builder.Services.AddScoped<IAuthService, AuthService>();
			builder.Services.AddScoped<ITransactionService, TransactionService>();
			builder.Services.AddScoped<ICardService, CardService>();

			// 4) Session Authentication Service
			builder.Services.AddScoped<ISessionAuthenticationService, SessionAuthenticationService>();

			// 5) Current Customer Service
			builder.Services.AddHttpContextAccessor();
			builder.Services.AddScoped<ICurrentCustomer, CurrentCustomer>();

			builder.Services.AddSingleton<PasswordResetQueue>();
			builder.Services.AddHostedService<PasswordResetWorker>();

			var app = builder.Build();

			// 生產環境錯誤頁與 HSTS
			if (!app.Environment.IsDevelopment())
			{
				app.UseExceptionHandler("/Home/Error");
				app.UseHsts();
			}

			app.UseHttpsRedirection();
			app.UseStaticFiles();

			app.UseRouting();

			// 启用自定义的会话身份验证中间件
			app.UseMiddleware<SessionAuthenticationMiddleware>();

			// 启用授权中间件
			app.UseAuthorization();

			// 傳統 MVC 路由（預設 Home/Index）
			app.MapControllerRoute(
				name: "default",
				pattern: "{controller=Home}/{action=Index}/{id?}");

			// 支援 attribute routing 的 API Controller
			app.MapControllers();

			app.Run();
		}
	}
}