using asiastencias_api.Src.Module.WorkOrder.Domain.Interfaces;
using asiastencias_api.Src.Module.WorkOrder.Domain;


namespace asiastencias_api.Src.Module.WorkOrder.Application
{
	public class UpdateWorkOrderApplication
	{
		private readonly IWorkOrderRepository WorkOrderRepository;

		public UpdateWorkOrderApplication(IWorkOrderRepository _workOrderRepository)
		{
			WorkOrderRepository = _workOrderRepository;
		}

		public async Task<ApiResponse<ApiResponseId>> updateWorkOrder(IUpdateWorkOrderInterface data)
		{
			try
			{
				var result = await WorkOrderRepository.updateWorkOrder(data);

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
					"Validación de negocio fallida al actualizar Orden de Trabajo.",
					400
				);
			}
		}
	}
}