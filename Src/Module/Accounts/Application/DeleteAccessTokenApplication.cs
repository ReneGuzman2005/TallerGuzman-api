using asiastencias_api.Src.Module.Accounts.Domain;

using asiastencias_api.Src.Module.Accounts.Domain.Interfaces;


namespace asiastencias_api.Src.Module.Accounts.Application
{
	public class DeleteAccessTokenApplication
	{

		public readonly IAccountRepository AccountRepository;

		public DeleteAccessTokenApplication(IAccountRepository _accountRepository)
		{
			AccountRepository = _accountRepository;
		}

		public async Task<ApiResponse<ApiRespondeId>> deleteAccessToken(IDeleteAccessTokenInterface data)
		{
			try
			{
				var result = await AccountRepository.deleteAccessToken(data);

				if (!result)
				{
					return new ApiResponse<ApiRespondeId>(
						false,
						"Error al eliminar token",
						500
					);
				}
				return new ApiResponse<ApiRespondeId>
					(
						true,
						"exit",
						201
					);
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "WARNING");
				return new ApiResponse<ApiRespondeId>(
					false,
					"datos no actualizados.",
					400
				);
			}
		}

	}
}
