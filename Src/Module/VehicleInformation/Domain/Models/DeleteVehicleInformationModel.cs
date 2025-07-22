using asiastencias_api.Src.Module.VehicleInformation.Domain.Interfaces;

namespace asiastencias_api.Src.Module.VehicleInformation.Domain.Models
{
	public class DeleteVehicleInformationModel : IDeleteVehicleInformationInterface
	{
		public int id { get; set; }
	}
}