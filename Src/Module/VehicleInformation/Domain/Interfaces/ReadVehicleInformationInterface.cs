namespace asiastencias_api.Src.Module.VehicleInformation.Domain.Interfaces
{
	public interface IReadVehicleInformationInterface
	{
		string? searchTerm { get; set; }

	}

	public interface IReadVehicleInformationResultInterface
	{
		int id { get; set; }
		string plates { get; set; }
		string owner { get; set; }
		string? description { get; set; }
		string entryDate { get; set; }
		string closureDate { get; set; }
		string createdAt { get; set; }
	}
}