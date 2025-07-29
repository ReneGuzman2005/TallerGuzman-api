

using asiastencias_api.Src.Module.Accounts.Domain;

using asiastencias_api.Src.Module.Accounts.Domain.Interfaces;

namespace asiastencias_api.Src.Module.Accounts.Application
{
	public class ReadAccountsApplication
	{
		public readonly IAccountRepository AccountRepository;

		public ReadAccountsApplication(IAccountRepository _accountRepository)
		{
			AccountRepository = _accountRepository;
		}

		public async Task<ApiResponse<List<IReadAccountsResultInterface>>> readAccount()
		{
			try
			{
				var resultList = await AccountRepository.readAccount();

				return new ApiResponse<List<IReadAccountsResultInterface>>
					(
						true,
						"exit",
						201,
						resultList
					);
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "WARNING");
				return new ApiResponse<List<IReadAccountsResultInterface>>
				(
					false,
					"Usuarios no existentes",
					400
				);
			}
		}

	}
}
