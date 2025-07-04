using asiastencias_api.Src.Module.Accounts.Infrastructure;


namespace asiastencias_api.Routes
{
	public static class AppMapRoutes
	{
		public static void RegisterAllRoutes(WebApplication app)
		{
			AccountsMapRoutes.Register(app);
		}
	}
}
