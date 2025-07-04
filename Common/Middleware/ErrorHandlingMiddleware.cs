


namespace asiastencias_api.Common.Middleware
{
	public class ErrorHandlingMiddleware
	{
		private readonly RequestDelegate _next;

		public ErrorHandlingMiddleware(RequestDelegate next)
		{
			_next = next;
		}

		public async Task Invoke(HttpContext context)
		{
			try
			{
				await _next(context);
			}
			catch (Exception ex)
			{
				logHelper.WriteLog($"ERROR: {ex.Message}");
				context.Response.StatusCode = 500;
				await context.Response.WriteAsync("An unexpected error occurred.");
			}
		}
	}
}
