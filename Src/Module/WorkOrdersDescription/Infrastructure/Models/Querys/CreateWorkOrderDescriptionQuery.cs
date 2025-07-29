namespace asiastencias_api.Src.Module.WorkOrderDescription.Infrastructure.Models.Querys
{
	public class CreateWorkOrderDescriptionQuery
	{
		public static string CreateWorkOrderDescription() =>
			@"
                INSERT INTO tg_work_order_descriptions 
                (
                    description,
                    amount,
                    id_tg_work_order,
                    created_at,
                    updated_at
                )
                VALUES 
                (
                    @description,
                    @amount,
                    @idWorkOrder,
                    CURRENT_TIMESTAMP,
                    CURRENT_TIMESTAMP
                )
                RETURNING id;";
	}
}