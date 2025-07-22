using asiastencias_api.Src.Module.VehicleInformation.Domain.Interfaces;

namespace asiastencias_api.Src.Module.VehicleInformation.Domain.Models
{
	public class UpdateVehicleInformationModel : IUpdateVehicleInformationInterface
	{
		public int id { get; set; }
		public string plates { get; set; }
		public string owner { get; set; }
		public string? description { get; set; }
	}
}