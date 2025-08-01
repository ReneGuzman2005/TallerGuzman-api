using asiastencias_api.Src.Module.WorkOrder.Domain.Interfaces;

namespace asiastencias_api.Src.Module.WorkOrder.Domain.Models
{
	public class ReadNumberWorkOrderResultModel : IReadNumberWorkOrderResultInterface
	{
		public int? numberWorkOrder { get; set; }
		public string? serialNumber { get; set; }

	}
}
