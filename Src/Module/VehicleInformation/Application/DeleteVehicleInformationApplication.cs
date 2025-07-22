using asiastencias_api.Src.Module.VehicleInformation.Domain;
using asiastencias_api.Src.Module.VehicleInformation.Domain.Interfaces;


namespace asiastencias_api.Src.Module.VehicleInformation.Application
{
	public class DeleteVehicleInformationApplication
	{
		private readonly IVehicleInformationRepository VehicleInformationRepository;

		public DeleteVehicleInformationApplication(IVehicleInformationRepository _vehicleInformationRepository)
		{
			VehicleInformationRepository = _vehicleInformationRepository;
		}

		public async Task<ApiResponse<ApiRespondeId>> deleteVehicleInformation(IDeleteVehicleInformationInterface data)
		{
			try
			{
				var result = await VehicleInformationRepository.deleteVehicleInformation(data);
				if (!result)
				{
					return new ApiResponse<ApiRespondeId>(
						false,
						"Información del Vehículo no encontrada o no se pudo eliminar",
						500
					);

				}
				return new ApiResponse<ApiRespondeId>
					(
						true,
						"exit",
						201
					);
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "WARNING");
				return new ApiResponse<ApiRespondeId>(
					false,
					"Datos de Información del Vehículo no eliminados.",
					400
				);
			}
		}
	}
}