namespace asiastencias_api.Src.Module.EmploymentSalary.Infrastructure.Models.Querys
{
	public class UpdateNewEmploymentSalaryQuery
	{
		public static string UpdateAndInsertNewSalary() => @"
        UPDATE tg_employment_salary 

        SET end_date = CURRENT_DATE, updated_at = CURRENT_TIMESTAMP 

        WHERE id_tg_employment = @idEmployment AND end_date IS NULL;

        INSERT INTO tg_employment_salary (
            id_tg_employment, 
            salary_month, 
            salary_hours, 
            salary_extra_hours, 
            start_date, 
            created_at

        ) VALUES (
            @idEmployment, 
            @salaryMonth, 
            @salaryHours, 
            @salaryExtraHours, 
            CURRENT_DATE, 
            CURRENT_TIMESTAMP
        );
    ";
	}
}
