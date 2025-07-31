using asiastencias_api.Common.PasswordHashService;
using asiastencias_api.Common.TokenService;
using asiastencias_api.Src.Module.Accounts.Application;
using asiastencias_api.Src.Module.Accounts.Domain;
using asiastencias_api.Src.Module.Accounts.Infrastructure.Models;
using Microsoft.Extensions.Configuration;

namespace asiastencias_api.Src.Module.Accounts.Infrastructure;
public static class AccountsModuleServices
{
	public static void AddAccountsModule(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddScoped<IAccountRepository, AccountModel>();

		services.AddScoped<CheckEmploymentIsverifiedApplication>();
		services.AddScoped<CreateAccountApplication>();
		services.AddScoped<ReadAccountsApplication>();
		services.AddScoped<UpdateAccountApplication>();
		services.AddScoped<DeleteAccountApplication>();
		services.AddScoped<DeleteAccessTokenApplication>();
		services.AddScoped<LoginApplication>();

		services.AddSingleton<PasswordHashService>();

		var jwtSecretKey = configuration["JwtSettings:SecretKey"];

		if (string.IsNullOrWhiteSpace(jwtSecretKey))
			throw new InvalidOperationException("JWT_SECRET_KEY no configurada.");

		services.AddSingleton<TokenService>(_ => new TokenService(jwtSecretKey));
	}
}
