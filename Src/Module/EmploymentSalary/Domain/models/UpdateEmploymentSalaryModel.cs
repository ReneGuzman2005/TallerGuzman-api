using asiastencias_api.Src.Module.EmploymentSalary.Domain.Interfaces;

namespace asiastencias_api.Src.Module.EmploymentSalary.Domain.models
{
	public class UpdateEmploymentSalaryModel : IUpdateEmploymentSalaryInterface
	{
		public int? id { get; set; }
		public decimal? salaryMonth { get; set; }
		public decimal? salaryHours { get; set; }
		public decimal? salaryExtraHours { get; set; }
		public int? standardDailyHours { get; set; }

	}
}
