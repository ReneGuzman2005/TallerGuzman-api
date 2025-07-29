namespace asiastencias_api.Src.Module.WorkOrderDescription.Infrastructure.Models.Querys
{
	public class DeleteWorkOrderDescriptionByWorkOrderQuery
	{
		public static string DeleteWorkOrderDescriptionsByWorkOrder() =>
			@"
				UPDATE tg_work_order_descriptions

				SET deleted_at = CURRENT_TIMESTAMP

				WHERE id_tg_work_order = @idWorkOrder;";
	}
}