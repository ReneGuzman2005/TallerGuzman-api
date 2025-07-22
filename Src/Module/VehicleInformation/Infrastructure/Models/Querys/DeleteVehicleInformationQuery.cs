namespace asiastencias_api.Src.Module.VehicleInformation.Infrastructure.Models.Querys
{
	public static class DeleteVehicleInformationQuery
	{
		public static string DeleteVehicleInformation() =>
			@"
			UPDATE tg_vehicle_information

			SET deleted_at = CURRENT_TIMESTAMP

			WHERE id = @id AND deleted_at IS NULL;";

	}
}