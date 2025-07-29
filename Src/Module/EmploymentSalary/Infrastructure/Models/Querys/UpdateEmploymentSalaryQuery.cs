namespace asiastencias_api.Src.Module.EmploymentSalary.Infrastructure.Models.Querys
{
	public class UpdateEmploymentSalaryQuery
	{
		public static string UpdateEmploymentSalary() =>
			@"
            WITH updated_salary AS (
              UPDATE tg_employment_salary

              SET 
                salary_month       = @salaryMonth,
                salary_hours       = @salaryHours,
                salary_extra_hours = @salaryExtraHours,
                updated_at         = CURRENT_TIMESTAMP

              WHERE id = @id

              RETURNING id_tg_employment
            )

            UPDATE tg_employment

            SET 
              standard_daily_hours = @standardDailyHours,
              updated_at           = CURRENT_TIMESTAMP

            WHERE id = (
              SELECT id_tg_employment 

              FROM updated_salary
            );
            ";
	}
}
