using asiastencias_api.Src.Module.VehicleInformation.Domain.Interfaces;


namespace asiastencias_api.Src.Module.VehicleInformation.Domain
{
	public interface IVehicleInformationRepository
	{
		Task<ICreateVehicleInformationResultInterface> createVehicleInformation(ICreateVehicleInformationInterface data);
		Task<IReadVehicleInformationResultInterface> readVehicleInformation(IReadVehicleInformationInterface data);
		Task<List<IReadAllVehicleInformationResultInterface>> readAllVehicleInformation();
		Task<bool> updateVehicleInformation(IUpdateVehicleInformationInterface data);
		Task<bool> deleteVehicleInformation(IDeleteVehicleInformationInterface data);
	}
}