using asiastencias_api.Src.Module.EmploymentSalary.Domain.Interfaces;

namespace asiastencias_api.Src.Module.EmploymentSalary.Domain.models
{
	public class CreateEmploymentSalaryModel : ICreateEmploymentSalaryInterface
	{
		public int idEmployment { get; set; }
		public decimal salaryMonth { get; set; }
		public decimal salaryHours { get; set; }
		public decimal salaryExtraHours { get; set; }
		public decimal? standardDailyHours { get; set; }

	}
	public class CreateEmploymentSalaryResultModel : ICreateEmploymentSalaryResultInterface
	{
		public bool success { get; set; }

		public int? id { get; set; }
	}
}
