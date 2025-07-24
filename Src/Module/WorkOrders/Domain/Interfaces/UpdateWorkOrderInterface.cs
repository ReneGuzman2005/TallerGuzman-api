using asiastencias_api.Src.Module.WorkOrder.Domain.Interfaces;

namespace asiastencias_api.Src.Module.WorkOrder.Domain.Interfaces
{
	public interface IUpdateWorkOrderInterface
	{
		int id { get; set; }
		int? status { get; set; }
		DateTime? closureDate { get; set; }
		int? idEmployment { get; set; }
		int? idVehicleInformation { get; set; }

	}
}
