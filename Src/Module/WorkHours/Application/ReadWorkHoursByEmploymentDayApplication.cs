using asiastencias_api.Src.Module.WorkHours.Domain;
using asiastencias_api.Src.Module.WorkHours.Domain.Interfaces;

namespace asiastencias_api.Src.Module.WorkHours.Application
{
	public class ReadWorkHoursByEmploymentDayApplication
	{
		private readonly IWorkHoursRepository workHoursRepository;

		public ReadWorkHoursByEmploymentDayApplication(IWorkHoursRepository _workHoursRepository)
		{
			workHoursRepository = _workHoursRepository;
		}

		public async Task<ApiResponse<IReadWorkHoursByEmploymentDayResultInterface>> readWorkHoursByEmploymentDay(IReadWorkHoursByEmploymentDayInterface data)
		{
			try
			{
				var result = await workHoursRepository.readWorkHoursByEmploymentDay(data);

				if (result == null)
				{
					return new ApiResponse<IReadWorkHoursByEmploymentDayResultInterface>(
						false,
						"Empleado no encontrado o no activo",
						404
					);
				}

				return new ApiResponse<IReadWorkHoursByEmploymentDayResultInterface>(
					true,
					"exit",
					200,
					result
				);
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "WARNING");
				return new ApiResponse<IReadWorkHoursByEmploymentDayResultInterface>(
					false,
					"Error al buscar empleado activo",
					400
				);
			}
		}
	}
}
