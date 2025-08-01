namespace asiastencias_api.Src.Module.WorkOrder.Infrastructure.Models.Querys
{
	public class ReadNumberWorkOrderQuery
	{
		public static string ReadNumberWorkOrder() =>
			@"
				SELECT id

				FROM tg_work_orders

				ORDER BY id DESC

				LIMIT 1;
			";

	}
}
