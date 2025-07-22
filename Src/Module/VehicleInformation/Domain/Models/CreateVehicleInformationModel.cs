using asiastencias_api.Src.Module.VehicleInformation.Domain.Interfaces;

namespace asiastencias_api.Src.Module.VehicleInformation.Domain.Models
{
	public class CreateVehicleInformationModel : ICreateVehicleInformationInterface
	{
		public string plates { get; set; }
		public string owner { get; set; }
		public string? description { get; set; }
	}

	public class CreateVehicleInformationResultModel : ICreateVehicleInformationResultInterface
	{
		public bool success { get; set; }
		public int? id { get; set; }
	}
}