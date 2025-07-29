namespace asiastencias_api.Src.Module.WorkOrderDescription.Infrastructure.Models.Querys
{
	public class DeleteWorkOrderDescriptionQuery
	{
		public static string DeleteWorkOrderDescription() =>
			@"
				UPDATE tg_work_order_descriptions

				SET deleted_at = CURRENT_TIMESTAMP

				WHERE id = @id;";
	}
}