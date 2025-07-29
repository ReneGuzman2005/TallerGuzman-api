using asiastencias_api.Src.Module.EmploymentSalary.Domain.Interfaces;

namespace asiastencias_api.Src.Module.EmploymentSalary.Infrastructure.Dtos
{
	public class UpdateEmploymentSalaryBodyDtos
	{
		[DecimalValidator]
		[Required]
		public decimal? salaryMonth { get; set; }

		[DecimalValidator]
		[Required]
		public decimal? salaryHours { get; set; }
		[DecimalValidator]
		[Required]
		public decimal? salaryExtraHours { get; set; }
		[Required]
		[Range(1, 10)]
		public int? standardDailyHours { get; set; }
	}

	public class UpdateEmploymentSalaryParamsDtos
	{
		[IdValidator]
		[Required]
		public int? id { get; set; }
	}
}
