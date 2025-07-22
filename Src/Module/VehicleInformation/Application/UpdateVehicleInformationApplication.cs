using asiastencias_api.Src.Module.VehicleInformation.Domain.Interfaces;
using asiastencias_api.Src.Module.VehicleInformation.Domain;


namespace asiastencias_api.Src.Module.VehicleInformation.Application
{
	public class UpdateVehicleInformationApplication
	{
		private readonly IVehicleInformationRepository VehicleInformationRepository;

		public UpdateVehicleInformationApplication(IVehicleInformationRepository _vehicleInformationRepository)
		{
			VehicleInformationRepository = _vehicleInformationRepository;
		}

		public async Task<ApiResponse<ApiRespondeId>> updateVehicleInformation(IUpdateVehicleInformationInterface data)
		{
			try
			{
				var result = await VehicleInformationRepository.updateVehicleInformation(data);

				if (!result)
				{
					return new ApiResponse<ApiRespondeId>
						(
							false,
							"Información del Vehículo no encontrada o no se pudo actualizar",
							500
						);
				}


				return new ApiResponse<ApiRespondeId>
					(
						true,
						"exit",
						200,
						new ApiRespondeId { Id = data.id }
					);

			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "WARNING");
				return new ApiResponse<ApiRespondeId>(
					false,
					"Validación de negocio fallida al actualizar Información del Vehículo.",
					400
				);
			}
		}
	}
}