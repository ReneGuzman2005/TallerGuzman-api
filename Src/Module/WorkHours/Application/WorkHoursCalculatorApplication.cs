using asiastencias_api.Src.Module.WorkHours.Domain;
using asiastencias_api.Src.Module.WorkHours.Domain.Interfaces;

namespace asiastencias_api.Src.Module.WorkHours.Application
{
	public class WorkHoursCalculatorApplication
	{
		private readonly IWorkHoursRepository workHoursRepository;
		public WorkHoursCalculatorApplication(IWorkHoursRepository _workHoursRepository)
		{
			workHoursRepository = _workHoursRepository;
		}
		public async Task<ApiResponse<IWorkHoursCalculatorResultInterface>> readWorkHoursByEmploymentDay(IWorkHoursCalculatorInterface data)
		{
			try
			{
				var result = await workHoursRepository.WorkHoursCalculator(data);

				if (result == null)
				{
					return new ApiResponse<IWorkHoursCalculatorResultInterface>(
						false,
						"Empleado no encontrado o no activo",
						404
					);
				}

				return new ApiResponse<IWorkHoursCalculatorResultInterface>(
					true,
					"exit",
					200,
					result
				);
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "WARNING");
				return new ApiResponse<IWorkHoursCalculatorResultInterface>(
					false,
					"Error al buscar empleado activo",
					400
				);
			}
		}
	}
}
