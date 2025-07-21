namespace asiastencias_api.Src.Module.EmploymentSalary.Infrastructure.Models.Querys
{
	public class DeleteEmploymentSalaryQuery
	{
		public static string DeleteEmploymentSalary() =>
			@"
			UPDATE tg_employment_salary

			SET deleted_at = CURRENT_TIMESTAMP

			WHERE id = @id;";
	}
}
