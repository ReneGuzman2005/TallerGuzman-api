using asiastencias_api.Src.Module.Employment.Domain.Interfaces;
using asiastencias_api.Src.Module.Employment.Domain;

namespace asiastencias_api.Src.Module.Employment.Application
{
	public class CreateEmploymentApplication
	{
		private readonly IEmploymentRepository EmploymentRepository;

		public CreateEmploymentApplication(IEmploymentRepository _employmentRepository)
		{
			EmploymentRepository = _employmentRepository;
		}

		public async Task<ApiResponse<ApiRespondeId>> createEmployment(ICreateEmploymentInterface data)
		{
			try
			{
				var result = await EmploymentRepository.createEmployment(data);

				if (!result.success)
				{
					return new ApiResponse<ApiRespondeId>
						(
							false,
							"Error al insertar Empleado",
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
