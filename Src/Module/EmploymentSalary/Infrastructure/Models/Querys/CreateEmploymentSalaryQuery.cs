namespace asiastencias_api.Src.Module.EmploymentSalary.Infrastructure.Models.Querys
{
	public class CreateEmploymentSalaryQuery
	{
		public static string CreateEmploymentSalary() =>
			   @"
				INSERT INTO tg_employment_salary 
					(
						salary_month,
						salary_hours,
						salary_extra_hours,
						start_date, 
						id_tg_employment
					)
				  VALUES 
					(
						@salaryMonth,
						@salaryHours,
						@salaryExtraHours,
						CURRENT_DATE,
						@idEmployment
					)
				RETURNING id;";
	}
}
