using asiastencias_api.Src.Module.WorkOrder.Domain.Interfaces;


namespace asiastencias_api.Src.Module.WorkOrder.Domain.Models
{
	public class CreateWorkOrderModel : ICreateWorkOrderInterface
	{
		public int? status { get; set; }
		public int idEmployment { get; set; }
		public int idVehicleInformation { get; set; }
		public IFormFile? filePdf { get; set; }
	}

	public class CreateWorkOrderResultModel : ICreateWorkOrderResultInterface
	{
		public bool success { get; set; }
		public int? id { get; set; }
	}
}