using asiastencias_api.Src.Module.EmploymentSalary.Domain.Interfaces;

namespace asiastencias_api.Src.Module.EmploymentSalary.Infrastructure.Dtos
{
	public class DeleteEmploymentSalaryParamsDtos : IDeleteEmploymentSalaryInterface
	{
		[IdValidator]
		[Required]
		public int id { get; set; }
	}
}
