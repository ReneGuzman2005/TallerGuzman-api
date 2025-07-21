using asiastencias_api.Src.Module.EmploymentSalary.Domain.Interfaces;

namespace asiastencias_api.Src.Module.EmploymentSalary.Domain.models
{
	public class DeleteEmploymentSalaryModel : IDeleteEmploymentSalaryInterface
	{
		public int id { get; set; }
	}
}
