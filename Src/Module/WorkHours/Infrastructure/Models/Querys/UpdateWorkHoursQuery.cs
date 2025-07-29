namespace asiastencias_api.Src.Module.WorkHours.Infrastructure.Models.Querys
{
	public class UpdateWorkHoursQuery
	{
		public static string UpdateWorkHours() =>
			@"
			UPDATE tg_work_hours

		    SET
				end_time = @endTime,
				total_hours = @totalHours,
				extra_hours = @extraHopurs,
				updated_at = CURRENT_TIMESTAMP

			WHERE id = @id;";
	}
}