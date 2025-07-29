namespace asiastencias_api.Src.Module.WorkOrder.Infrastructure.Models.Querys
{
	public class CreateDocumentWorkOrderQuery
	{
		public static string CreateDocumentWorkOrder() =>
			   @"
				INSERT INTO tg_order_document
					(
						document,
						id_tg_work_order,
						created_at
					)
				  VALUES
					(
						@document,
						@idWorkOrder,
						CURRENT_TIMESTAMP
					)
				RETURNING id;";
	}
}