using asiastencias_api.Src.Module.VehicleInformation.Domain;
using asiastencias_api.Src.Module.VehicleInformation.Domain.Interfaces;


namespace asiastencias_api.Src.Module.VehicleInformation.Application
{
	public class ReadAllVehicleInformationApplication
	{
		private readonly IVehicleInformationRepository VehicleInformationRepository;

		public ReadAllVehicleInformationApplication(IVehicleInformationRepository _vehicleInformationRepository)
		{
			VehicleInformationRepository = _vehicleInformationRepository;
		}

		public async Task<ApiResponse<List<IReadAllVehicleInformationResultInterface>>> readAllVehicleInformation()
		{
			try
			{
				var result = await VehicleInformationRepository.readAllVehicleInformation();

				return new ApiResponse<List<IReadAllVehicleInformationResultInterface>>(
					true,
					"exit",
					200,
					result
				);
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "WARNING");
				return new ApiResponse<List<IReadAllVehicleInformationResultInterface>>(
					false,
					"Error al buscar Información del Vehículo.",
					400
				);
			}
		}
	}
}