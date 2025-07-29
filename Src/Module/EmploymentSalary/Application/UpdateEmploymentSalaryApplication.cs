using asiastencias_api.Src.Module.EmploymentSalary.Domain;
using asiastencias_api.Src.Module.EmploymentSalary.Domain.Interfaces;

namespace asiastencias_api.Src.Module.EmploymentSalary.Application
{
	public class UpdateEmploymentSalaryApplication
	{
		private readonly IEmploymentSalaryRepository EmploymentSalaryRepository;

		public UpdateEmploymentSalaryApplication(IEmploymentSalaryRepository _EmploymentSalaryRepository)
		{
			EmploymentSalaryRepository = _EmploymentSalaryRepository;
		}

		public async Task<ApiResponse<ApiResponseId>> updateEmploymentSalary(IUpdateEmploymentSalaryInterface data)
		{
			try
			{
				var result = await EmploymentSalaryRepository.updateEmploymentSalary(data);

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
