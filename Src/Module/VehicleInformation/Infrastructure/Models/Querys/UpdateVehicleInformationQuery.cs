namespace asiastencias_api.Src.Module.VehicleInformation.Infrastructure.Models.Querys
{
	public static class UpdateVehicleInformationQuery
	{
		public static string UpdateVehicleInformation() =>
			 @"UPDATE tg_vehicle_information

				SET
					plates = @plates,
					owner = @owner,
					description = @description,
					updated_at = CURRENT_TIMESTAMP

				WHERE id = @id AND deleted_at IS NULL;";

	}
}