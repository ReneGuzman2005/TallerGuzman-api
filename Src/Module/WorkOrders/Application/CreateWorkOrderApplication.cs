using asiastencias_api.Src.Module.WorkOrder.Domain.Interfaces;
using asiastencias_api.Src.Module.WorkOrder.Domain;


namespace asiastencias_api.Src.Module.WorkOrder.Application
{
	public class CreateWorkOrderApplication
	{
		private readonly IWorkOrderRepository WorkOrderRepository;

		public CreateWorkOrderApplication(IWorkOrderRepository _workOrderRepository)
		{
			WorkOrderRepository = _workOrderRepository;
		}

		public async Task<ApiResponse<ApiRespondeId>> createWorkOrder(ICreateWorkOrderInterface data)
		{
			try
			{
				var result = await WorkOrderRepository.createWorkOrder(data);

				if (!result.success)
				{
					return new ApiResponse<ApiRespondeId>
						(
							false,
							"Error al insertar la Orden de Trabajo",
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
					"Validación de negocio fallida al crear Orden de Trabajo.",
					400
				);
			}
		}
	}
}