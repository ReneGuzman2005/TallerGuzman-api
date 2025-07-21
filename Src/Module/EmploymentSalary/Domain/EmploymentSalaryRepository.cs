using asiastencias_api.Src.Module.EmploymentSalary.Domain.Interfaces;

namespace asiastencias_api.Src.Module.EmploymentSalary.Domain
{
	public interface IEmploymentSalaryRepository
	{
		Task<ICreateEmploymentSalaryResultInterface> createEmploymentSalary(ICreateEmploymentSalaryInterface data);

		Task<List<IReadEmploymentsSalaryResultInterface>> readEmploymentsSalary();

		Task<bool> updateEmploymentSalary(IUpdateEmploymentSalaryInterface data);

		Task<bool> updateNewEmploymentSalary(IUpdateNewEmploymentSalaryInterface data);

		Task<bool> deleteEmploymentSalary(IDeleteEmploymentSalaryInterface data);
	}
}
