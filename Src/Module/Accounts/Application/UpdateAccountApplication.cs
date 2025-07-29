
using asiastencias_api.Src.Module.Accounts.Domain;
using asiastencias_api.Src.Module.Accounts.Domain.Interfaces;


namespace asiastencias_api.Src.Module.Accounts.Application
{
	public class UpdateAccountApplication
	{
		public readonly IAccountRepository AccountRepository;

		public UpdateAccountApplication(IAccountRepository _accountRepository)
		{
			AccountRepository = _accountRepository;
		}

		public async Task<ApiResponse<ApiResponseId>> updateAccount(IUpdateAccountInterface data)
		{
			try
			{
				var result = await AccountRepository.updateAccount(data);

				if (!result)
				{
					return new ApiResponse<ApiResponseId>
						(
							false,
							"Error al actualizar usuario",
							500
						);
				}
				return new ApiResponse<ApiResponseId>
					(
						true,
						"exit",
						201
					);
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "WARNING");
				return new ApiResponse<ApiResponseId>(
					false,
					"datos no actualizados.",
					400
				);
			}
		}
	}

}

