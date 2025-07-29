namespace asiastencias_api.Src.Module.EmploymentSalary.Domain.Interfaces
{
	public interface IUpdateEmploymentSalaryInterface
	{
		int? id { get; set; }
		decimal? salaryMonth { get; set; }
		decimal? salaryHours { get; set; }
		decimal? salaryExtraHours { get; set; }
		int? standardDailyHours { get; set; }

	}
}
