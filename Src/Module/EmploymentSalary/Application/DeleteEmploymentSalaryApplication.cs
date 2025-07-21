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

		public async Task<ApiResponse<ApiRespondeId>> deleteEmploymentSalary(IDeleteEmploymentSalaryInterface data)
		{
			try
			{
				var result = await EmploymentSalaryRepository.deleteEmploymentSalary(data);

				if (!result)
				{
					return new ApiResponse<ApiRespondeId>(
						false,
						"Empleado no encontrado",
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
					"datos no eliminados.",
					400
				);
			}
		}
	}
}
