using asiastencias_api.Src.Module.EmploymentSalary.Domain;
using asiastencias_api.Src.Module.EmploymentSalary.Domain.Interfaces;

namespace asiastencias_api.Src.Module.EmploymentSalary.Application
{
	public class DeleteEmploymentSalaryApplication
	{
		private readonly IEmploymentSalaryRepository EmploymentSalaryRepository;

		public DeleteEmploymentSalaryApplication(IEmploymentSalaryRepository _EmploymentSalaryRepository)
		{
			EmploymentSalaryRepository = _EmploymentSalaryRepository;
		}

		public async Task<ApiResponse<ApiResponseId>> deleteEmploymentSalary(IDeleteEmploymentSalaryInterface data)
		{
			try
			{
				var result = await EmploymentSalaryRepository.deleteEmploymentSalary(data);

				if (!result)
				{
					return new ApiResponse<ApiResponseId>(
						false,
						"Empleado no encontrado",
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
					"datos no eliminados.",
					400
				);
			}
		}
	}
}
