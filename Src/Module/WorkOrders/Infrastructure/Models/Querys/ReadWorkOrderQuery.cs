namespace asiastencias_api.Src.Module.WorkOrder.Infrastructure.Models.Querys
{
	public class ReadWorkOrderQuery
	{
		public static string ReadWorkOrder() =>
			@"
            SELECT
                tg_work_orders.id,
                tg_work_orders.status,
                TO_CHAR(tg_work_orders.closure_date, 'DD/MM/YYYY') AS ClosureDate,
                TO_CHAR(tg_work_orders.created_at, 'DD/MM/YYYY') AS CreatedAt,
                tg_work_orders.id_tg_vehicle_information AS idVehicleInformation,
                tg_vehicle_information.plates AS plates,
                tg_vehicle_information.owner AS owner,
    			COALESCE(SUM(tg_work_order_descriptions.amount), 0) AS totalAmount


            FROM tg_work_orders

            INNER JOIN tg_vehicle_information 
                ON tg_work_orders.id_tg_vehicle_information = tg_vehicle_information.id

    		LEFT JOIN tg_work_order_descriptions
	    		ON tg_work_orders.id = tg_work_order_descriptions.id_tg_work_order

            WHERE tg_work_orders.deleted_at IS NULL

            GROUP BY
			    tg_work_orders.id,
			    tg_work_orders.status,
			    tg_work_orders.closure_date,
			    tg_work_orders.created_at,
			    tg_work_orders.id_tg_vehicle_information,
			    tg_vehicle_information.plates,
			    tg_vehicle_information.owner;";
	}
}

