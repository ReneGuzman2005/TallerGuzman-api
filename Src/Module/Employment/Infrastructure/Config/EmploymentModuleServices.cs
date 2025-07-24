using asiastencias_api.Src.Module.Employment.Application;
using asiastencias_api.Src.Module.Employment.Domain;
using asiastencias_api.Src.Module.Employment.Infrastructure.Models;

namespace asiastencias_api.Src.Module.Employment.Infrastructure.Config
{
	public static class EmploymentModuleServices
	{
		public static void AddEmploymentModule(this IServiceCollection services)
		{
			services.AddScoped<IEmploymentRepository, EmploymentModel>();

			services.AddScoped<CreateEmploymentApplication>();
			services.AddScoped<ReadEmploymentApplication>();
			services.AddScoped<ReadAllEmploymentApplication>();
			services.AddScoped<DeleteEmploymentApplication>();
		}
	}
}
