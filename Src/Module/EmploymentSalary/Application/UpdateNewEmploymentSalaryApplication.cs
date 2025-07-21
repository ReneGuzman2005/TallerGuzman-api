using asiastencias_api.Src.Module.EmploymentSalary.Domain;
using asiastencias_api.Src.Module.EmploymentSalary.Domain.Interfaces;

namespace asiastencias_api.Src.Module.EmploymentSalary.Application
{
	public class UpdateNewEmploymentSalaryApplication
	{
		private readonly IEmploymentSalaryRepository EmploymentSalaryRepository;

		public UpdateNewEmploymentSalaryApplication(IEmploymentSalaryRepository _EmploymentSalaryRepository)
		{
			EmploymentSalaryRepository = _EmploymentSalaryRepository;
		}
		public async Task<ApiResponse<ApiRespondeId>> updateNewEmploymentSalary(IUpdateNewEmploymentSalaryInterface data)
		{
			try
			{
				var result = await EmploymentSalaryRepository.updateNewEmploymentSalary(data);

				if (!result)
				{
					return new ApiResponse<ApiRespondeId>
						(
							false,
							"Error al actualizar usuario",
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
