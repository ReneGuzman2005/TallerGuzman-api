using asiastencias_api.Src.Module.WorkOrder.Domain.Interfaces;

namespace asiastencias_api.Src.Module.WorkOrder.Domain.Models
{
	public class UpdateWorkOrderModel : IUpdateWorkOrderInterface
	{
		public int id { get; set; }
		public int? status { get; set; }
		public DateTime? closureDate { get; set; }
		public int? idEmployment { get; set; }
		public int? idVehicleInformation { get; set; }
	}
}