namespace asiastencias_api.Src.Module.EmploymentSalary.Domain.Interfaces
{
	public interface ICreateEmploymentSalaryInterface
	{
		int idEmployment { get; set; }
		decimal salaryMonth { get; set; }
		decimal salaryHours { get; set; }
		decimal salaryExtraHours { get; set; }
		decimal? standardDailyHours { get; set; }
	}
	public interface ICreateEmploymentSalaryResultInterface
	{
		bool success { get; set; }
		int? id { get; set; }
	}
}
