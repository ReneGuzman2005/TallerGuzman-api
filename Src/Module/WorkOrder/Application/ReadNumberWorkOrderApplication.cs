using asiastencias_api.Common.GenerateSerialNumber;
using asiastencias_api.Src.Module.WorkOrder.Domain.Interfaces;
using asiastencias_api.Src.Module.WorkOrder.Domain.Models;

namespace asiastencias_api.Src.Module.WorkOrder.Application
{
	public class ReadNumberWorkOrderApplication
	{
		private readonly IWorkOrderRepository workOrderRepository;

		public ReadNumberWorkOrderApplication(IWorkOrderRepository _workOrderRepository)
		{
			workOrderRepository = _workOrderRepository;
		}
		public async Task<ApiResponse<IReadNumberWorkOrderResultInterface>> readNumberWorkOrder()
		{
			try
			{
				var result = await workOrderRepository.readNumberWorkOrder();
				var number = result.numberWorkOrder ?? 0;
				var serialNumber = GenerateSerialNumberServices.CreateSerialNumber(number);
				var data = new ReadNumberWorkOrderResultModel
				{
					serialNumber = serialNumber
				};
				if (result == null)
				{
					return new ApiResponse<IReadNumberWorkOrderResultInterface>(
						false,
						"NUmero de órdenes de trabajo no encontradas",
						404
					);
				}

				return new ApiResponse<IReadNumberWorkOrderResultInterface>(
				true,
					"exit",
					200,
					data
				);
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "WARNING");
				return new ApiResponse<IReadNumberWorkOrderResultInterface>(
					false,
					"error al buscar numero de  órdenes de trabajo.",
					400
				);
			}
		}
	}
}
