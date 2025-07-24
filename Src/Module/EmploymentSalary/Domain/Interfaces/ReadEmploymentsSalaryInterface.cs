namespace asiastencias_api.Src.Module.EmploymentSalary.Domain.Interfaces
{
	public interface IReadEmploymentsSalaryResultInterface
	{
		int id { get; set; }
		string? fullName { get; set; }
		decimal? salaryMonth { get; set; }
		decimal? salaryHours { get; set; }
		decimal? salaryExtraHours { get; set; }
		DateTime? startDate { get; set; }

		int? paidFortnights { get; set; }

	}
}