

using asiastencias_api.Src.Module.Accounts.Domain;

using asiastencias_api.Src.Module.Accounts.Domain.Interfaces;


namespace asiastencias_api.Src.Module.Accounts.Application
{
	public class CreateAccountApplication
	{
		public readonly IAccountRepository AccountRepository;

		public CreateAccountApplication(IAccountRepository repository)
		{
			AccountRepository = repository;
		}

		public async Task<ApiResponse<ApiRespondeId>> CreateAccount(ICreateAcccountInterface data)
		{
			try
			{
				var result = await AccountRepository.createAccount(data);

				if (!result.success)
				{
					return new ApiResponse<ApiRespondeId>
						(
							false,
							"Error al insertar usuario",
							500
						);
				}
				return new ApiResponse<ApiRespondeId>
					(
						true,
						"exit",
						201,
						new ApiRespondeId { Id = result.id }
					);
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "WARNING");
				return new ApiResponse<ApiRespondeId>(
					false,
					"Validación de negocio fallida.",
					400
				);
			}

		}
	}
}
