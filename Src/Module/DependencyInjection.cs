using asiastencias_api.Src.Module.Accounts.Infrastructure;
using asiastencias_api.Src.Module.Employment.Infrastructure.Config;
using asiastencias_api.Src.Module.EmploymentSalary.Infrastructure.Config;
using asiastencias_api.Src.Module.VehicleInformation.Infrastructure.Config;
using asiastencias_api.Src.Module.WorkHours.Infrastructure.Config;
using asiastencias_api.Src.Module.WorkOrder.Infrastructure.Config;
using asiastencias_api.Src.Module.WorkOrdersDescription.Infrastructure.Config;

namespace asiastencias_api.Src.Module
{
	public static class DependencyInjection
	{
		public static void AddProjectServices(this IServiceCollection services, IConfiguration configuration)
		{
			services.AddAccountsModule(configuration);
			services.AddEmploymentModule();
			services.AddEmploymentsSalaryModule();
			services.AddVehicleInformationModule();
			services.AddWorkOrderModule();
			services.AddWorkHoursModule();
			services.AddWorkOrderDescriptionsModule();

		}
	}
}
