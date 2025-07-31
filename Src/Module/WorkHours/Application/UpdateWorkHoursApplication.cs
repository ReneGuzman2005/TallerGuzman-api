using asiastencias_api.Src.Module.WorkHours.Domain;
using asiastencias_api.Src.Module.WorkHours.Domain.Interfaces;
using asiastencias_api.Src.Module.WorkHours.Domain.Models;

namespace asiastencias_api.Src.Module.WorkHours.Application
{
	public class UpdateWorkHoursApplication
	{
		private readonly IWorkHoursRepository workHoursRepository;

		public UpdateWorkHoursApplication(IWorkHoursRepository _workHoursRepository)
		{
			workHoursRepository = _workHoursRepository;
		}

		public async Task<ApiResponse<ApiResponseId>> updateWorkHours(IUpdateWorkHoursInterface data)
		{
			try
			{

				var workHoursCalculator = await workHoursRepository.WorkHoursCalculator(new WorkHoursCalculatorModel { id = data.id });

				var startTime = workHoursCalculator.startTime;
				var endTime = data.endTime.Value;
				var standardDailyHours = workHoursCalculator.standardDailyHours;

				decimal totalHours = (decimal)(endTime - startTime).TotalHours;
				decimal extraHours = Math.Max(0, totalHours - standardDailyHours);

				Console.WriteLine($"[DEBUG] totalHours: {totalHours}, extraHours: {extraHours}");

				var updateData = new UpdateWorkHoursModel
				{
					id = data.id,
					endTime = endTime,
					totalHours = totalHours,
					extraHours = extraHours
				};

				var result = await workHoursRepository.updateWorkHours(updateData);

				if (!result)
				{
					return new ApiResponse<ApiResponseId>
						(
							false,
							"Orden de Trabajo no encontrada o no se pudo actualizar",
							500
						);
				}

				return new ApiResponse<ApiResponseId>
					(
						true,
						"exit",
						200,
						new ApiResponseId { Id = data.id }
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
