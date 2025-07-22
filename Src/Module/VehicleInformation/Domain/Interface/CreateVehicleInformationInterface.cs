namespace asiastencias_api.Src.Module.VehicleInformation.Domain.Interfaces
{
	public interface ICreateVehicleInformationInterface
	{
		string plates { get; set; }
		string owner { get; set; }
		string? description { get; set; }
	}

	public interface ICreateVehicleInformationResultInterface
	{
		bool success { get; set; }
		int? id { get; set; }
	}
}