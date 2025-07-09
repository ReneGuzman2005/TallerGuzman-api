
namespace asiastencias_api.Src.Module
{
	public static class DependencyInjection
	{
		public static void AddProjectServices(this IServiceCollection services, IConfiguration configuration)
		{
			services.AddAccountsModule(configuration);
			// Y así los demás módulos…
		}
	}
}
