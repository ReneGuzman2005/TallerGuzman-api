using asiastencias_api.Src.Module.WorkOrder.Domain.Interfaces;
using asiastencias_api.Src.Module.WorkOrders.Domain.Interfaces;

namespace asiastencias_api.Src.Module.WorkOrder.Application
{
	public class CreateDocumentWorkOrderApplication
	{
		private readonly IWorkOrderRepository WorkOrderRepository;

		public CreateDocumentWorkOrderApplication(IWorkOrderRepository _workOrderRepository)
		{
			WorkOrderRepository = _workOrderRepository;
		}

		public async Task<ApiResponse<ApiResponseId>> createDocumentWorkOrder(ICreateDocumentWorkOrderInterface data)
		{
			try
			{
				var result = await WorkOrderRepository.createDocumentWorkOrder(data);

				if (!result.success)
				{
					return new ApiResponse<ApiResponseId>
						(
							false,
							"Error al insertar el documento Orden de Trabajo",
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
					"Validación de negocio fallida al crear he insertar documento Orden de Trabajo.",
					400
				);
			}
		}
	}
}
