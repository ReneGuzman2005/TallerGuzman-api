using asiastencias_api.Src.Module.WorkOrder.Domain.Interfaces;
using asiastencias_api.Src.Module.WorkOrder.Infrastructure.Models;
using asiastencias_api.Src.Module.WorkOrder.Application;

namespace asiastencias_api.Src.Module.WorkOrder.Infrastructure.Config
{
	public static class WorkOrderModuleServices
	{
		public static void AddWorkOrderModule(this IServiceCollection services)
		{
			services.AddScoped<IWorkOrderRepository, WorkOrderModel>();

			services.AddScoped<CreateWorkOrderApplication>();
			services.AddScoped<CreateDocumentWorkOrderApplication>();
			services.AddScoped<ReadWorkOrderApplication>();
			services.AddScoped<ReadNumberWorkOrderApplication>();
			services.AddScoped<FilterWorkOrderApplication>();
			services.AddScoped<UpdateWorkOrderApplication>();
			services.AddScoped<DeleteWorkOrderApplication>();
		}
	}
}