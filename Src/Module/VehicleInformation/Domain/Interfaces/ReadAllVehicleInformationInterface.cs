namespace asiastencias_api.Src.Module.VehicleInformation.Domain.Interfaces
{
	public interface IReadAllVehicleInformationResultInterface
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