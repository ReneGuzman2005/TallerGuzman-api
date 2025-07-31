namespace asiastencias_api.Src.Module.WorkHours.Infrastructure.Models.Querys
{
	public class FilterWorkHoursQuery
	{
		public static string FilterWorkHours() => @"
            SELECT
                twh.id,
                twh.work_date AS workDate,
                twh.start_time AS startTime,
                twh.end_time AS endTime,
                twh.total_hours AS totalHours,
                twh.extra_hours AS extraHours,
                te.full_name AS fullName,
                (SELECT ts.salary_month FROM tg_employment_salary ts WHERE ts.id_tg_employment = te.id AND ts.end_date IS NULL ORDER BY ts.start_date DESC LIMIT 1) AS amountSalary

            FROM tg_work_hours twh

            INNER JOIN tg_employment te ON twh.id_tg_employment = te.id

            WHERE twh.deleted_at IS NULL

            AND (@day IS NULL OR twh.work_date = @day)
            AND (@Week IS NULL OR EXTRACT(WEEK FROM twh.work_date) = @Week)
            AND (@fortnight IS NULL OR FLOOR((EXTRACT(DAY FROM twh.work_date) - 1) / 15) + 1 = @fortnight)
            AND (@month IS NULL OR EXTRACT(MONTH FROM twh.work_date) = @month)
            AND (@year IS NULL OR EXTRACT(YEAR FROM twh.work_date) = @year)

            ORDER BY twh.work_date DESC, twh.start_time DESC;";
	}
}