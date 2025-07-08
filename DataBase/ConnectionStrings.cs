using Npgsql;


namespace asiastencias_api.DataBase
{
	public class ConnectionStrings
	{
		public static string GetConnectionString()
		{
			var dbHost = Environment.GetEnvironmentVariable("DB_HOST");
			var dbPort = Environment.GetEnvironmentVariable("DB_PORT");
			var dbName = Environment.GetEnvironmentVariable("DB_NAME");
			var dbUser = Environment.GetEnvironmentVariable("DB_USER");
			var dbPassword = Environment.GetEnvironmentVariable("DB_PASSWORD");

			return $"Host={dbHost};Port={dbPort};Database={dbName};Username={dbUser};Password={dbPassword};SSL Mode=Require";
		}
	}

	public static class VerificationDB
	{
		public static void VeryficationConnection()
		{
			try
			{
				using (var connection = new NpgsqlConnection(ConnectionStrings.GetConnectionString()))
				{
					connection.Open();
					if (connection.State == System.Data.ConnectionState.Open)
					{

						Console.WriteLine("\n\n######################### \n   C O N E C T E D!\n#########################\n\n");
						Console.WriteLine($"\n\nEstado inicial: {connection.State}\n");

					}
					else
					{
						Console.WriteLine($"Estado inicial: {connection.State}\n");
						Console.WriteLine("#\r\n FAIL \r\n #");

					}
				}


			}
			catch (Exception)
			{
				logHelper.WriteLog("Problemas de conexion", "ERROR");
				throw;
			}
		}

	}

	public class DB : Idb
	{
		public NpgsqlConnection db()
		{
			return new NpgsqlConnection(ConnectionStrings.GetConnectionString());
		}

	}


}