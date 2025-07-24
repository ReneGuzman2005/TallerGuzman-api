using asiastencias_api.Src.Module.EmploymentSalary.Domain.Interfaces;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace asiastencias_api.Src.Module.EmploymentSalary.Domain.models
{
	public class UpdateNewEmploymentSalaryModel : IUpdateNewEmploymentSalaryInterface
	{
		public int? id { get; set; }
		public int idEmployment { get; set; }
		public decimal? salaryMonth { get; set; }
		public decimal? salaryHours { get; set; }
		public decimal? salaryExtraHours { get; set; }
	}
}