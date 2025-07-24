using asiastencias_api.Src.Module.WorkOrder.Domain;
using asiastencias_api.Src.Module.WorkOrder.Domain.Interfaces;


namespace asiastencias_api.Src.Module.WorkOrder.Application
{
	public class DeleteWorkOrderApplication
	{
		private readonly IWorkOrderRepository WorkOrderRepository;

		public DeleteWorkOrderApplication(IWorkOrderRepository _workOrderRepository)
		{
			WorkOrderRepository = _workOrderRepository;
		}

		public async Task<ApiResponse<ApiRespondeId>> deleteWorkOrder(IDeleteWorkOrderInterface data)
		{
			try
			{
				var result = await WorkOrderRepository.deleteWorkOrder(data);
				if (!result)
				{
					return new ApiResponse<ApiRespondeId>(
						false,
						"Orden de Trabajo no encontrada o no se pudo eliminar",
						500
					);
				}
				return new ApiResponse<ApiRespondeId>
					(
						true,
						"exit",
						201
					);
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "WARNING");
				return new ApiResponse<ApiRespondeId>(
					false,
					"Datos de Orden de Trabajo no eliminados.",
					400
				);
			}
		}
	}
}