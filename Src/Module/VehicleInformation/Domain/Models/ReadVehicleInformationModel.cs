using asiastencias_api.Src.Module.VehicleInformation.Domain.Interfaces;

namespace asiastencias_api.Src.Module.VehicleInformation.Domain.Models
{
	public class ReadVehicleInformationModel : IReadVehicleInformationInterface
	{
		public string? searchTerm { get; set; }

	}

	public class ReadVehicleInformationResultModel : IReadVehicleInformationResultInterface
	{
		public int id { get; set; }
		public string plates { get; set; }
		public string owner { get; set; }
		public string? description { get; set; }
		public string entryDate { get; set; }
		public string closureDate { get; set; }
		public string createdAt { get; set; }
	}
}