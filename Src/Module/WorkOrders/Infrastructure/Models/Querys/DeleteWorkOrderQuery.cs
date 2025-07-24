namespace asiastencias_api.Src.Module.WorkOrder.Infrastructure.Models.Querys
{
	public class DeleteWorkOrderQuery
	{
		public static string DeleteWorkOrder() =>
			@"
			UPDATE tg_work_orders

			SET deleted_at = CURRENT_TIMESTAMP

			WHERE id = @id;";
	}
}