namespace asiastencias_api.Src.Module.WorkHours.Infrastructure.Models.Querys
{
	public class WorkHoursCalculatorQuery
	{
		public static string workHoursCalculator() =>
			@"
            SELECT 
                tg_work_hours.start_time As startTime, 
                tg_employment.standard_daily_hours AS standardDailyHours
            FROM tg_work_hours

            JOIN tg_employment 
                ON tg_work_hours.id_tg_employment = tg_employment.id

            WHERE tg_work_hours.id = @id;
            ";

	}
}