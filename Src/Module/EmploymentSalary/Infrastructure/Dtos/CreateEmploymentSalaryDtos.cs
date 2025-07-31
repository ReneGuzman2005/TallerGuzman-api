using asiastencias_api.Src.Module.EmploymentSalary.Domain.models;

namespace asiastencias_api.Src.Module.EmploymentSalary.Infrastructure.Dtos
{
	public class CreateEmploymentSalaryDtos : CreateEmploymentSalaryModel
	{
		[IdValidator]
		[Required]
		public int idEmployment { get; set; }

		[DecimalValidator]
		[Required]
		public decimal salaryMonth { get; set; }

		[DecimalValidator]
		[Required]
		public decimal salaryHours { get; set; }
		[DecimalValidator]
		[Required]
		public decimal salaryExtraHours { get; set; }
		[Required]
		[Range(1, 10)]
		public decimal? standardDailyHours { get; set; }

	}
	public class CreateEmploymentSalaryResultDtos : CreateEmploymentSalaryResultModel
	{
		public bool success { get; set; }

		public int id { get; set; }
	}
}
