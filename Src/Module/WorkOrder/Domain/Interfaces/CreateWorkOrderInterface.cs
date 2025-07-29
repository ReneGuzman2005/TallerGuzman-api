namespace asiastencias_api.Src.Module.WorkOrder.Domain.Interfaces
{
	public interface ICreateWorkOrderInterface
	{
		int? status { get; set; }
		int idEmployment { get; set; }
		int idVehicleInformation { get; set; }
		IFormFile? filePdf { get; set; }
	}

	public interface ICreateWorkOrderResultInterface
	{
		bool success { get; set; }
		int? id { get; set; }
	}
}