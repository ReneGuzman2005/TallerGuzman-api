using asiastencias_api.Src.Module.WorkHours.Domain;
using asiastencias_api.Src.Module.WorkHours.Domain.Interfaces;

namespace asiastencias_api.Src.Module.WorkHours.Application
{
	public class CreateWorkHoursApplication
	{
		private readonly IWorkHoursRepository workHoursRepository;

		public CreateWorkHoursApplication(IWorkHoursRepository _workHoursRepository)
		{
			workHoursRepository = _workHoursRepository;
		}

		public async Task<ApiResponse<ApiResponseId>> createWorkHours(ICreateWorkHoursInterface data)
		{
			try
			{
				var result = await workHoursRepository.createWorkHours(data);

				if (!result.success)
				{
					return new ApiResponse<ApiResponseId>
						(
							false,
							"Error al insertar su horario laboral",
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
					"Validación de negocio fallida al crear Información del Vehículo.",
					400
				);
			}
		}
	}
}
