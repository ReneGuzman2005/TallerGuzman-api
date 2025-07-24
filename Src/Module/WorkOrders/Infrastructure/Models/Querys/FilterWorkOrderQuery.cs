namespace asiastencias_api.Src.Module.WorkOrder.Infrastructure.Models.Querys
{
	public class FilterWorkOrderQuery
	{
		public static string FilterWorkOrder() => @"
		SELECT
			tg_work_orders.id,
			tg_work_orders.status,
			tg_work_orders.closure_date AS closureDate,
			tg_work_orders.created_at AS createdAt,
			tg_work_orders.updated_at AS updatedAt,
			tg_work_orders.deleted_at AS deletedAt,
			tg_work_orders.id_tg_employment AS idEmployment,
			tg_work_orders.id_tg_vehicle_information AS idVehicleInformation,
			tg_employment.full_name AS employmentName,
			tg_vehicle_information.plates AS plates,
			tg_vehicle_information.owner AS owner,
			COALESCE(SUM(tg_work_order_descriptions.amount), 0) AS amountTotal

		FROM tg_work_orders

		INNER JOIN tg_employment
			ON tg_work_orders.id_tg_employment = tg_employment.id

		INNER JOIN tg_vehicle_information 
			ON tg_work_orders.id_tg_vehicle_information = tg_vehicle_information.id

		LEFT JOIN tg_work_order_descriptions
			ON tg_work_orders.id = tg_work_order_descriptions.id_tg_work_order

		WHERE tg_work_orders.deleted_at IS NULL
			AND (@plates IS NULL OR tg_vehicle_information.plates ILIKE '%' || @plates || '%')
			AND (@owner IS NULL OR tg_vehicle_information.owner ILIKE '%' || @owner || '%')
			AND (@employmentName IS NULL OR tg_employment.full_name ILIKE '%' || @employmentName || '%')
			AND (@createdAt IS NULL OR DATE(tg_work_orders.created_at) = CAST(@createdAt AS DATE))

		GROUP BY
			tg_work_orders.id,
			tg_work_orders.status,
			tg_work_orders.closure_date,
			tg_work_orders.created_at,
			tg_work_orders.updated_at,
			tg_work_orders.deleted_at,
			tg_work_orders.id_tg_employment,
			tg_work_orders.id_tg_vehicle_information,
			tg_employment.full_name,
			tg_vehicle_information.plates,
			tg_vehicle_information.owner;";

	}
}