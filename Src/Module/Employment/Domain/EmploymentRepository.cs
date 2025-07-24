using asiastencias_api.Src.Module.Employment.Domain.Interfaces;


namespace asiastencias_api.Src.Module.Employment.Domain
{
	public interface IEmploymentRepository
	{
		Task<ICreateEmploymentResultInterface> createEmployment(ICreateEmploymentInterface data);
		Task<IReadEmploymentResultInterface> readEmployment(IReadEmploymentInterface data);
		Task<List<IReadAllEmploymentResultInterface>> readAllEmployment();
		Task<bool> deleteEmployment(IDeleteEmploymentInterface data);
	}
}
