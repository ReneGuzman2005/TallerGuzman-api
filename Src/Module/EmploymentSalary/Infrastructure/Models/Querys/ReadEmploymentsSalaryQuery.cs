namespace asiastencias_api.Src.Module.EmploymentSalary.Infrastructure.Models.Querys
{
	public class ReadEmploymentsSalaryQuery
	{
		public static string ReadEmploymentsSalary() =>
			@"
            SELECT 
                tg_employment_salary.id,
                tg_employment.full_name AS fullName,
                tg_employment_salary.salary_month AS salarymonth,
                tg_employment_salary.salary_hours AS salaryHours,
                tg_employment_salary.salary_extra_hours AS salaryExtraHours,
                tg_employment_salary.start_date AS startDate,
    
            FLOOR((CURRENT_DATE - tg_employment_salary.start_date) / 15) AS paidFortnights

            FROM tg_employment_salary

            INNER JOIN tg_employment 
                ON tg_employment.id = tg_employment_salary.id_tg_employment

            WHERE tg_employment_salary.end_date IS NULL
              AND tg_employment_salary.deleted_at IS NULL

            ORDER BY tg_employment_salary.start_date DESC;
            ";
	}
}
