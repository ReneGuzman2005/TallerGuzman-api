

namespace asiastencias_api.Common.Middleware
{
	public class LoggingMiddleware
	{
		private readonly RequestDelegate _next;
		public LoggingMiddleware(RequestDelegate next)
		{
			_next = next;
		}

		public async Task Invoke(HttpContext context)
		{
			logHelper.WriteLog($"Request a {context.Request.Path}");

			await _next(context);

			logHelper.WriteLog($"Response: {context.Response.StatusCode}");
		}
	}

}
