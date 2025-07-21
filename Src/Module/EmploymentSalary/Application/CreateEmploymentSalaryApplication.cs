using asiastencias_api.Src.Module.EmploymentSalary.Domain;
using asiastencias_api.Src.Module.EmploymentSalary.Domain.Interfaces;

namespace asiastencias_api.Src.Module.EmploymentSalary.Application
{
	public class CreateEmploymentSalaryApplication
	{
		private readonly IEmploymentSalaryRepository EmploymentSalaryRepository;

		public CreateEmploymentSalaryApplication(IEmploymentSalaryRepository _EmploymentSalaryRepository)
		{
			EmploymentSalaryRepository = _EmploymentSalaryRepository;
		}

		public async Task<ApiResponse<ApiRespondeId>> createEmploymentSalary(ICreateEmploymentSalaryInterface data)
		{
			try
			{
				var result = await EmploymentSalaryRepository.createEmploymentSalary(data);

				if (!result.success)
				{
					return new ApiResponse<ApiRespondeId>
						(
							false,
							"Error al insertar salario",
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
