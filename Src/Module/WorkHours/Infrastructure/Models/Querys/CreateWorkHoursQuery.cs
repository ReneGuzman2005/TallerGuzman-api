namespace asiastencias_api.Src.Module.WorkHours.Infrastructure.Models.Querys
{
	public class CreateWorkHoursQuery
	{
		public static string CreateWorkHours() =>
			   @"
				INSERT INTO tg_work_hours
					(
						work_date,
						start_time,
						id_tg_employment,
						created_at
					)
				  VALUES
					(
						@workDate,
						@startTime,
						@idEmployment,
						CURRENT_TIMESTAMP
					)
				RETURNING id;";
	}
}