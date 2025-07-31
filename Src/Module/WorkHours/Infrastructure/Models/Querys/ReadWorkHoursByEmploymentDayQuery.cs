namespace asiastencias_api.Src.Module.WorkHours.Infrastructure.Models.Querys
{
	public class ReadWorkHoursByEmploymentDayQuery
	{
		public static string ReadWorkHoursByEmploymentDay() =>
			@"
            SELECT
                tg_work_hours.id,
                tg_work_hours.total_hours AS totalHours,
                tg_work_hours.extra_hours AS extraHours,
                tg_work_hours.work_date AS workDate,
                tg_work_hours.start_time AS startTime,
                tg_work_hours.end_time AS endTime,
                tg_employment.full_name AS fullName

            FROM tg_work_hours 

            INNER JOIN tg_employment 
                ON tg_work_hours.id_tg_employment = tg_employment.id

            WHERE tg_work_hours.id_tg_employment = @idEmployment

              AND tg_work_hours.deleted_at IS NULL;";
	}
}