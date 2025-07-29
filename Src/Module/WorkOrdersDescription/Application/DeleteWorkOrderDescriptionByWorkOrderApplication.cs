using asiastencias_api.Src.Module.WorkOrderDescription.Domain;
using asiastencias_api.Src.Module.WorkOrderDescription.Domain.Interfaces;


namespace asiastencias_api.Src.Module.WorkOrderDescription.Application
{
	public class DeleteWorkOrderDescriptionByWorkOrderApplication
	{
		private readonly IWorkOrderDescriptionRepository workOrderDescriptionRepository;

		public DeleteWorkOrderDescriptionByWorkOrderApplication(IWorkOrderDescriptionRepository _workOrderDescriptionRepository)
		{
			workOrderDescriptionRepository = _workOrderDescriptionRepository;
		}

		public async Task<ApiResponse<bool>> deleteWorkOrderDescriptionsByWorkOrder(IDeleteWorkOrderDescriptionByWorkOrderInterface data)
		{
			try
			{
				var result = await workOrderDescriptionRepository.deleteWorkOrderDescriptionsByWorkOrder(data);

				if (!result)
				{
					return new ApiResponse<bool>(
						false,
						"Error al eliminar descripciones de órdenes de trabajo por ID de orden de trabajo.",
						500
					);
				}

				return new ApiResponse<bool>(
					true,
					"Descripciones de órdenes de trabajo eliminadas exitosamente por ID de orden de trabajo.",
					200
				);
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- APPLICATION.deleteWorkOrderDescriptionsByWorkOrder");
				return new ApiResponse<bool>(
					false,
					"Error al eliminar descripciones de órdenes de trabajo por ID de orden de trabajo.",
					400
				);
			}
		}
	}
}