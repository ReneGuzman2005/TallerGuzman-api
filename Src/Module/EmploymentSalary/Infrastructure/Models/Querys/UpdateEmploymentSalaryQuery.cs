namespace asiastencias_api.Src.Module.EmploymentSalary.Infrastructure.Models.Querys
{
	public class UpdateEmploymentSalaryQuery
	{
		public static string UpdateEmploymentSalary() =>
			@"
			UPDATE tg_employment_salary

		    SET 
				salary_month = @salaryMonth,
				salary_hours = @salaryHours,
				updated_at = CURRENT_TIMESTAMP

			WHERE id = @id;";
	}
}
