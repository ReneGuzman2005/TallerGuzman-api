

using asiastencias_api.Common.PasswordHashService;
using asiastencias_api.Src.Module.Accounts.Domain;

using asiastencias_api.Src.Module.Accounts.Domain.Interfaces;


namespace asiastencias_api.Src.Module.Accounts.Application
{
	public class DeleteAccountApplication
	{
		public readonly IAccountRepository AccountRepository;

		public DeleteAccountApplication(IAccountRepository _accountRepository)
		{
			AccountRepository = _accountRepository;

		}

		public async Task<ApiResponse<ApiResponseId>> deleteAccount(IDeleteAccountInterface data)
		{
			try
			{

				var result = await AccountRepository.deleteAccount(data);

				if (!result)
				{
					return new ApiResponse<ApiResponseId>(
						false,
						"usuario no encontrado",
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
