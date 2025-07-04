

namespace asiastencias_api.Common.Helpers
{
	public static class logHelper
	{
		private static readonly string logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Common", "Logs", "logs.log");

		public static void WriteLog(string message, string level = "INFO")
		{
			var logMessage = $"[{DateTime.Now}] {level}: {message}";
			Console.WriteLine(logMessage);

			Directory.CreateDirectory(Path.GetDirectoryName(logFilePath));

			using (StreamWriter writer = File.AppendText(logFilePath))
			{
				writer.WriteLine(logMessage);
			}
		}
	}

}
