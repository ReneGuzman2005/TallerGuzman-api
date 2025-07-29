using asiastencias_api.Src.Module.WorkHours.Domain;
using asiastencias_api.Src.Module.WorkHours.Domain.Interfaces;


namespace asiastencias_api.Src.Module.WorkHours.Application
{
	public class FilterWorkHoursApplication
	{
		private readonly IWorkHoursRepository workHoursRepository;

		public FilterWorkHoursApplication(IWorkHoursRepository _workHoursRepository)
		{
			workHoursRepository = _workHoursRepository;
		}
		public async Task<ApiResponse<List<IFilterWorkHoursResultInterface>>> filterWorkHours(IFilterWorkHoursInterface data)
		{
			try
			{
				var result = await workHoursRepository.filterWorkHours(data);

				if (result == null)
				{
					return new ApiResponse<List<IFilterWorkHoursResultInterface>>(
						false,
						"Orden de Trabajo no encontrada",
						404
					);
				}

				return new ApiResponse<List<IFilterWorkHoursResultInterface>>(
					true,
					"exit",
					200,
					result
				);
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "WARNING");
				return new ApiResponse<List<IFilterWorkHoursResultInterface>>(
					false,
					"Error al buscar Orden de Trabajo.",
					400
				);
			}
		}
	}
}
