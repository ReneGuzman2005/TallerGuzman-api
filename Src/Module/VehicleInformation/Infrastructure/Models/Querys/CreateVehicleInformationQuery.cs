namespace asiastencias_api.Src.Module.VehicleInformation.Infrastructure.Models.Querys
{
	public static class CreateVehicleInformationQuery
	{
		public static string CreateVehicleInformation() =>
			 @"
                INSERT INTO tg_vehicle_information 
				(
					plates,
					owner,
					description
				)
				VALUES 
				(
					@plates,
					@owner, 
					@Description
				)
				RETURNING id;";
	}
}