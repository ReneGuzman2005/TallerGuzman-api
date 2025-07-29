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

		public async Task<ApiResponse<ApiResponseId>> deleteVehicleInformation(IDeleteVehicleInformationInterface data)
		{
			try
			{
				var result = await VehicleInformationRepository.deleteVehicleInformation(data);
				if (!result)
				{
					return new ApiResponse<ApiResponseId>(
						false,
						"Información del Vehículo no encontrada o no se pudo eliminar",
						500
					);

				}
				return new ApiResponse<ApiResponseId>
					(
						true,
						"exit",
						201
					);
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "WARNING");
				return new ApiResponse<ApiResponseId>(
					false,
					"Datos de Información del Vehículo no eliminados.",
					400
				);
			}
		}
	}
}