namespace asiastencias_api.Src.Module.WorkHours.Infrastructure.Models.Querys
{
	public class ReadWorkHoursByEmploymentDayQuery
	{
		public static string ReadWorkHoursByEmploymentDay() =>
			@"
            SELECT
                twh.id,
                twh.total_hours AS totalHours,
                twh.extra_hours AS extraHours,
                twh.work_date AS workDate,
                twh.start_time AS startTime,
                twh.end_time AS endTime,
                te.full_name AS fullName
            FROM tg_work_hours twh
            INNER JOIN tg_employment te ON twh.id_tg_employment = te.id
            WHERE twh.id_tg_employment = @idEmployment
              AND twh.work_date = @day
              AND twh.deleted_at IS NULL;";
	}
}