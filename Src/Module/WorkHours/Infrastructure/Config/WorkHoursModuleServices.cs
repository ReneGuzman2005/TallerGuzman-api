using asiastencias_api.Src.Module.WorkHours.Application;
using asiastencias_api.Src.Module.WorkHours.Domain;
using asiastencias_api.Src.Module.WorkHours.Infrastructure.Models;

namespace asiastencias_api.Src.Module.WorkHours.Infrastructure.Config
{
	public static class WorkHoursModuleServices
	{
		public static void AddWorkHoursModule(this IServiceCollection services)
		{
			services.AddScoped<IWorkHoursRepository, WorkHoursModel>();

			services.AddScoped<CreateWorkHoursApplication>();
			services.AddScoped<ReadWorkHoursByEmploymentDayApplication>();
			services.AddScoped<FilterWorkHoursApplication>();
			services.AddScoped<WorkHoursCalculatorApplication>();
			services.AddScoped<UpdateWorkHoursApplication>();
		}
	}
}
