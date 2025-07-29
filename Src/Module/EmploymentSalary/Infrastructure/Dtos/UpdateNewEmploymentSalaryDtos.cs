using asiastencias_api.Src.Module.EmploymentSalary.Domain.Interfaces;

namespace asiastencias_api.Src.Module.EmploymentSalary.Infrastructure.Dtos
{
	public class UpdateNewEmploymentSalaryBodyDtos
	{
		[IdValidator]
		[Required]
		public int idEmployment { get; set; }

		[DecimalValidator]
		[Required]
		public decimal? salaryMonth { get; set; }

		[DecimalValidator]
		[Required]
		public decimal salaryHours { get; set; }

		[DecimalValidator]
		[Required]
		public decimal? salaryExtraHours { get; set; }

	}

	public class UpdateNewEmploymentSalaryParamsDtos
	{
		[IdValidator]
		[Required]
		public int? id { get; set; }

	}
}
