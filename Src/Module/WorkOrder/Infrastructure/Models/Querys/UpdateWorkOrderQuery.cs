namespace asiastencias_api.Src.Module.WorkOrder.Infrastructure.Models.Querys
{
	public class UpdateWorkOrderQuery
	{
		public static string UpdateWorkOrder() =>
			@"
			UPDATE tg_work_orders

		    SET
				status = @status,
				closure_date = @closureDate,
				id_tg_employment = @idEmployment,
				id_tg_vehicle_information = @idVehicleInformation,
				updated_at = CURRENT_TIMESTAMP

			WHERE id = @id;";
	}
}