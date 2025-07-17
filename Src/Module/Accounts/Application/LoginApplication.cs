using asiastencias_api.Common.PasswordHashService;
using asiastencias_api.Src.Module.Accounts.Domain;
using asiastencias_api.Src.Module.Accounts.Domain.Interfaces;
using asiastencias_api.Src.Module.Accounts.Domain.Models;

namespace asiastencias_api.Src.Module.Accounts.Application
{
	public class LoginApplication
	{
		public readonly IAccountRepository AccountRepository;

		private readonly PasswordHashService passwordService;


		public LoginApplication(IAccountRepository _accountRepository, PasswordHashService _passwordService)
		{
			AccountRepository = _accountRepository;
			passwordService = _passwordService;

		}

		public async Task<ApiResponse<ILoginResultInterface>> login(ILoginInterface data)
		{
			try
			{
				var result = await AccountRepository.login(data);


				if (result == null)
				{
					return new ApiResponse<ILoginResultInterface>
					(
						false,
						"Usuario no encontrado",
						404
					);
				}

				var passwordMatch = passwordService.VerifyPassword(data.password, result.passwordHash);

				if (!passwordMatch)
				{
					return new ApiResponse<ILoginResultInterface>
					(
						false,
						"Contraseña incorrecta",
						401
					);
				}

				if (!result.isActive)
				{
					return new ApiResponse<ILoginResultInterface>
						(
							false,
							"Usuario no activo",
							500
						);
				}

				var createAccessToken = await AccountRepository.createAccessToken(
					new CreateAccessTokenModel
					{
						username = data.username,
						idAccount = result.idAccount,
						idAppRole = result.idAppRole
					}
				);

				if (!createAccessToken.success)
				{
					return new ApiResponse<ILoginResultInterface>
						(
							false,
							"erro al crear el token",
							500
						);
				}

				var responseData = new LoginResultWithModel
				{
					success = result.success,
					idAccount = result.idAccount,
					username = data.username,
					passwordHash = result.passwordHash,
					isActive = result.isActive,
					idAppRole = result.idAppRole,
					accessToken = createAccessToken.access_token
				};

				return new ApiResponse<ILoginResultInterface>
					(
						true,
						"exit",
						201,
						responseData
					);

			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "WARNING");
				return new ApiResponse<ILoginResultInterface>
				(
					false,
					"Usuarios no existentes",
					400
				);
			}

		}
	}
}
