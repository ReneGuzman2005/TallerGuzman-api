using asiastencias_api.Src.Module.VehicleInformation.Domain;
using asiastencias_api.Src.Module.VehicleInformation.Domain.Interfaces;


namespace asiastencias_api.Src.Module.VehicleInformation.Application
{
	public class ReadVehicleInformationApplication
	{
		private readonly IVehicleInformationRepository VehicleInformationRepository;

		public ReadVehicleInformationApplication(IVehicleInformationRepository _vehicleInformationRepository)
		{
			VehicleInformationRepository = _vehicleInformationRepository;
		}

		public async Task<ApiResponse<IReadVehicleInformationResultInterface>> readVehicleInformation(IReadVehicleInformationInterface data)
		{
			try
			{
				var result = await VehicleInformationRepository.readVehicleInformation(data);

				if (result == null)
				{
					return new ApiResponse<IReadVehicleInformationResultInterface>(
						false,
						"Información del Vehículo no encontrada",
						404
					);
				}

				return new ApiResponse<IReadVehicleInformationResultInterface>(
					true,
					"exit",
					200,
					result
				);
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "WARNING");
				return new ApiResponse<IReadVehicleInformationResultInterface>(
					false,
					"Error al buscar Información del Vehículo.",
					400
				);
			}
		}
	}
}