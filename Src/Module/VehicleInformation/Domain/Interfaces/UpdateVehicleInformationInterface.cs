namespace asiastencias_api.Src.Module.VehicleInformation.Domain.Interfaces
{
	public interface IUpdateVehicleInformationInterface
	{
		int id { get; set; }
		string plates { get; set; }
		string owner { get; set; }
		string? description { get; set; }
	}
}
