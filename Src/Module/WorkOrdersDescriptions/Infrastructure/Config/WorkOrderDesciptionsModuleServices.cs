using asiastencias_api.Src.Module.WorkOrderDescription.Application;
using asiastencias_api.Src.Module.WorkOrderDescription.Domain;
using asiastencias_api.Src.Module.WorkOrderDescription.Infrastructure.Models;


namespace asiastencias_api.Src.Module.WorkOrdersDescriptions.Infrastructure.Config
{
	public static class WorkOrderDesciptionsModuleServices
	{
		public static void AddWorkOrderDescriptionsModule(this IServiceCollection services)
		{
			services.AddScoped<IWorkOrderDescriptionRepository, WorkOrderDescriptionModel>();

			services.AddScoped<CreateWorkOrderDescriptionApplication>();
			services.AddScoped<ReadWorkOrderDescriptionApplication>();
			services.AddScoped<UpdateWorkOrderDescriptionApplication>();
			services.AddScoped<DeleteWorkOrderDescriptionApplication>();
			services.AddScoped<DeleteWorkOrderDescriptionByWorkOrderApplication>();
		}
	}
}
