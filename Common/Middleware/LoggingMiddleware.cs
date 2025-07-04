

namespace asiastencias_api.common.middleware
{
	public class loggingMiddleware
	{
		private readonly RequestDelegate _next;
		public loggingMiddleware(RequestDelegate next)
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
