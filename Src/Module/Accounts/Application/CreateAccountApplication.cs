using asiastencias_api.Src.Module.Accounts.Domain;

using asiastencias_api.Src.Module.Accounts.Domain.Interfaces;
using asiastencias_api.Src.Module.Accounts.Domain.Models;


namespace asiastencias_api.Src.Module.Accounts.Application
{
	public class CreateAccountApplication
	{
		public readonly IAccountRepository AccountRepository;

		public CreateAccountApplication(IAccountRepository _accountRepository)
		{
			AccountRepository = _accountRepository;
		}

		public async Task<ApiResponse<ApiResponseId>> CreateAccount(ICreateAccountInterface data)
		{
			try
			{
				var result = await AccountRepository.createAccount(data);


				var checkUsernameExistsResult = await AccountRepository.checkUsernameExists(new CheckUsernameExistsModels { username = data.username });

				if (checkUsernameExistsResult)
				{
					return new ApiResponse<ApiResponseId>(
						false,
						"Lo sentimos, pero el nombre de **USUARIO** que has elegido ya está registrado. Por favor, intenta con otro.",
						409
					);
				}
				if (!result.success)
				{
					return new ApiResponse<ApiResponseId>
						(
							false,
							"Error al insertar usuario",
							500
						);
				}
				return new ApiResponse<ApiResponseId>
					(
						true,
						"exit",
						201,
						new ApiResponseId { Id = result.id }
					);
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "WARNING");
				return new ApiResponse<ApiResponseId>(
					false,
					"Validación de negocio fallida.",
					400
				);
			}

		}
	}
}
