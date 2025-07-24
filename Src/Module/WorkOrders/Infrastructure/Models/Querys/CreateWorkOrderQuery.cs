namespace asiastencias_api.Src.Module.WorkOrder.Infrastructure.Models.Querys
{
	public class CreateWorkOrderQuery
	{
		public static string CreateWorkOrder() =>
			   @"
				INSERT INTO tg_work_orders
					(
						status,
						id_tg_employment,
						id_tg_vehicle_information,
						created_at
					)
				  VALUES
					(
						@status,
						@idEmployment,
						@idVehicleInformation,
						CURRENT_TIMESTAMP
					)
				RETURNING id;";
	}
}