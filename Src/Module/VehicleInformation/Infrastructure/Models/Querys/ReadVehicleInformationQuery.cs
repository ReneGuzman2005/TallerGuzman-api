namespace asiastencias_api.Src.Module.VehicleInformation.Infrastructure.Models.Querys
{
	public static class ReadVehicleInformationQuery
	{
		public static string ReadVehicleInformation() =>
			@"
				SELECT

					id,
					plates,
					owner,
					description,
					TO_CHAR(entry_date, 'DD/MM/YYYY') AS EntryDate,
					TO_CHAR(closure_date, 'DD/MM/YYYY') AS ClosureDate,
					TO_CHAR(created_at, 'DD/MM/YYYY') AS CreatedAt

				FROM tg_vehicle_information

				WHERE deleted_at IS NULL
				  AND (
						plates ILIKE '%' || @searchTerm || '%'
					 OR owner ILIKE '%' || @searchTerm || '%'
					 OR description ILIKE '%' || @searchTerm || '%'
				  );";
	}
}