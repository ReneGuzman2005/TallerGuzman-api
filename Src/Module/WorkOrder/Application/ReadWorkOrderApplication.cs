using asiastencias_api.Src.Module.WorkOrder.Domain.Interfaces;

namespace asiastencias_api.Src.Module.WorkOrder.Application
{
	public class ReadWorkOrderApplication
	{
		private readonly IWorkOrderRepository workOrderRepository;

		public ReadWorkOrderApplication(IWorkOrderRepository _workOrderRepository)
		{
			workOrderRepository = _workOrderRepository;
		}

		public async Task<ApiResponse<List<IReadWorkOrderInterface>>> readWorkOrder()
		{
			try
			{
				var result = await workOrderRepository.readWorkOrder();

				if (result == null || result.Count == 0)
				{
					return new ApiResponse<List<IReadWorkOrderInterface>>(
						false,
						"órdenes de trabajo no encontradas",
						404
					);
				}

				return new ApiResponse<List<IReadWorkOrderInterface>>(
					true,
					"exit",
					200,
					result
				);
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "WARNING");
				return new ApiResponse<List<IReadWorkOrderInterface>>(
					false,
					"error al buscar órdenes de trabajo.",
					400
				);
			}
		}

	}
}
