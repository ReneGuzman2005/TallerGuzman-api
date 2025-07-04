namespace asiastencias_api.Src.Module.Accounts.Infrastructure
{
	public static class AccountsMapRoutes
	{
		public static void Register(WebApplication app)
		{
			app.MapControllerRoute(
				name: "AccountsModule",
				pattern: "v1/account/{id?}",
				defaults: new { controller = "Account" }
			);
		}
	}
}

