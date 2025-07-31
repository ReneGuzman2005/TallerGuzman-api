using asiastencias_api.Src.Module.Accounts.Domain;
using asiastencias_api.Src.Module.Accounts.Domain.Interfaces;

namespace asiastencias_api.Src.Module.Accounts.Application
{
	public class CheckEmploymentIsverifiedApplication
	{
		public readonly IAccountRepository AccountRepository;

		public CheckEmploymentIsverifiedApplication(IAccountRepository _accountRepository)
		{
			AccountRepository = _accountRepository;
		}

		public async Task<ApiResponse<ApiResponseId>> checkEmploymentIsverified(ICheckEmploymentIsverifiedInterface data)
		{
			try
			{
				var result = await AccountRepository.checkEmploymentIsverified(data);

				if (!result)
				{
					return new ApiResponse<ApiResponseId>
						(
							false,
							"Error al buscar empleado",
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
					"no se encuenta al usaurio",
					400
				);
			}
		}
	}
}
