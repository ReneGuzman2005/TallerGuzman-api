using asiastencias_api.Src.Module.EmploymentSalary.Domain.Interfaces;

namespace asiastencias_api.Src.Module.EmploymentSalary.Domain.models
{
	public class ReadEmploymentSalaryModel : IReadEmploymentsSalaryResultInterface
	{
		public int id { get; set; }
		public string? fullName { get; set; }

		public decimal? salaryMonth { get; set; }

		public decimal? salaryHours { get; set; }

		public DateTime? startDate { get; set; }

		public int? paidFortnights { get; set; }
	}
}
