using asiastencias_api.Src.Module.VehicleInformation.Domain.Interfaces;
using asiastencias_api.Src.Module.VehicleInformation.Domain;


namespace asiastencias_api.Src.Module.VehicleInformation.Application
{
	public class CreateVehicleInformationApplication
	{
		private readonly IVehicleInformationRepository VehicleInformationRepository;

		public CreateVehicleInformationApplication(IVehicleInformationRepository _vehicleInformationRepository)
		{
			VehicleInformationRepository = _vehicleInformationRepository;
		}

		public async Task<ApiResponse<ApiResponseId>> createVehicleInformation(ICreateVehicleInformationInterface data)
		{
			try
			{
				var result = await VehicleInformationRepository.createVehicleInformation(data);

				if (!result.success)
				{
					return new ApiResponse<ApiResponseId>
						(
							false,
							"Error al insertar Información del Vehículo",
							500
						);
				}

				return new ApiResponse<ApiResponseId>
					(
						true,
						"exit",
						201,
						new ApiResponseId { Id = result.id }
					);

			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "WARNING");
				return new ApiResponse<ApiResponseId>(
					false,
					"Validación de negocio fallida al crear Información del Vehículo.",
					400
				);
			}
		}
	}
}