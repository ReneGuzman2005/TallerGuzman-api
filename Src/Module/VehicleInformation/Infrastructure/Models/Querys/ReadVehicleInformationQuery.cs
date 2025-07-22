namespace asiastencias_api.Src.Module.VehicleInformation.Infrastructure.Models.Querys
{
	public static class ReadVehicleInformationQuery
	{
		public static string ReadVehicleInformationById() =>
			@"
				SELECT

					id,
					plates,
					owner,
					description,
					TO_CHAR(entry_date, 'MM/DD/YYYY') AS EntryDate,
					TO_CHAR(closure_date, 'MM/DD/YYYY') AS ClosureDate,
					TO_CHAR(created_at, 'MM/DD/YYYY') AS CreatedAt

				FROM tg_vehicle_information

				WHERE id = @id AND deleted_at IS NULL;";

	}
}