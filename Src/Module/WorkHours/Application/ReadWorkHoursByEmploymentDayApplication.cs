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
						"Orden de Trabajo no encontrada",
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
					"Error al buscar Orden de Trabajo.",
					400
				);
			}
		}
	}
}
