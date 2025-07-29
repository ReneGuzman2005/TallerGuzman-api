using asiastencias_api.Src.Module.WorkOrder.Domain.Interfaces;


namespace asiastencias_api.Src.Module.WorkOrder.Application
{
	public class FilterWorkOrderApplication
	{
		private readonly IWorkOrderRepository workOrderRepository;

		public FilterWorkOrderApplication(IWorkOrderRepository _workOrderRepository)
		{
			workOrderRepository = _workOrderRepository;
		}

		public async Task<ApiResponse<List<IFilterWorkOrdersResultInterface>>> filterWorkOrder(IFilterWorkOrdersInterface data)
		{
			try
			{
				var result = await workOrderRepository.filterWorkOrders(data);

				if (result == null)
				{
					return new ApiResponse<List<IFilterWorkOrdersResultInterface>>(
						false,
						"Orden de Trabajo no encontrada",
						404
					);
				}

				return new ApiResponse<List<IFilterWorkOrdersResultInterface>>(
					true,
					"exit",
					200,
					result
				);
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "WARNING");
				return new ApiResponse<List<IFilterWorkOrdersResultInterface>>(
					false,
					"Error al buscar Orden de Trabajo.",
					400
				);
			}
		}
	}
}