using asiastencias_api.Src.Module.VehicleInformation.Application;
using asiastencias_api.Src.Module.VehicleInformation.Domain;
using asiastencias_api.Src.Module.VehicleInformation.Infrastructure.Models;

namespace asiastencias_api.Src.Module.VehicleInformation.Infrastructure.Config
{
	public static class VehicleInformationModuleServices
	{
		public static void AddVehicleInformationModule(this IServiceCollection services)
		{
			services.AddScoped<IVehicleInformationRepository, VehicleInformationModel>();

			services.AddScoped<CreateVehicleInformationApplication>();
			services.AddScoped<ReadVehicleInformationApplication>();
			services.AddScoped<ReadAllVehicleInformationApplication>();
			services.AddScoped<UpdateVehicleInformationApplication>();
			services.AddScoped<DeleteVehicleInformationApplication>();
		}
	}
}
