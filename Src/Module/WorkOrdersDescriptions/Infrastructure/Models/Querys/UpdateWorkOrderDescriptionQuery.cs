namespace asiastencias_api.Src.Module.WorkOrderDescription.Infrastructure.Models.Querys
{
	public class UpdateWorkOrderDescriptionQuery
	{
		public static string UpdateWorkOrderDescription() =>
			@"
                UPDATE tg_work_order_descriptions

                SET 
                    description = @description,
                    amount = @amount,
                    id_tg_work_order = @idWorkOrder,
                    updated_at = CURRENT_TIMESTAMP

                WHERE id = @id;";
	}
}