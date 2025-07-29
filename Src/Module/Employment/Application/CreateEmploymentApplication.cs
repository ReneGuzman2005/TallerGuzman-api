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

		public async Task<ApiResponse<ApiResponseId>> createEmployment(ICreateEmploymentInterface data)
		{
			try
			{
				var result = await EmploymentRepository.createEmployment(data);

				if (!result.success)
				{
					return new ApiResponse<ApiResponseId>
						(
							false,
							"Error al insertar Empleado",
							500
						);
				}

				return new ApiResponse<ApiResponseId>
					(
						true,
						"exit",
						201,
						new ApiResponseId { Id = result.id }
					);

			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "WARNING");
				return new ApiResponse<ApiResponseId>(
					false,
					"Validación de negocio fallida.",
					400
				);
			}
		}
	}
}
