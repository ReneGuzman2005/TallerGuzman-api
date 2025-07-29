namespace asiastencias_api.Src.Module.WorkOrderDescription.Infrastructure.Models.Querys
{
	public class ReadWorkOrderDescriptionQuery
	{
		public static string ReadWorkOrderDescriptionsByWorkOrderId() =>
			@"
                SELECT 
                    id,
                    description,
                    amount,
                    id_tg_work_order AS idWorkOrder

                FROM tg_work_order_descriptions

                WHERE id_tg_work_order = @idWorkOrder
                AND deleted_at IS NULL;";
	}
}