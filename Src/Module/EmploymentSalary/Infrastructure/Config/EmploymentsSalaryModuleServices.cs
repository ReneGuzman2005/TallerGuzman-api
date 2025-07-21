using asiastencias_api.Src.Module.EmploymentSalary.Application;
using asiastencias_api.Src.Module.EmploymentSalary.Domain;
using asiastencias_api.Src.Module.EmploymentSalary.Infrastructure.Models;

namespace asiastencias_api.Src.Module.EmploymentSalary.Infrastructure.Config
{
	public static class EmploymentsSalaryModuleServices
	{
		public static void AddEmploymentsSalaryModule(this IServiceCollection services)
		{
			services.AddScoped<IEmploymentSalaryRepository, EmploymentSalaryModel>();

			services.AddScoped<CreateEmploymentSalaryApplication>();
			services.AddScoped<ReadEmploymentsSalaryApplication>();
			services.AddScoped<UpdateEmploymentSalaryApplication>();
			services.AddScoped<UpdateNewEmploymentSalaryApplication>();
			services.AddScoped<DeleteEmploymentSalaryApplication>();
		}
	}
}
