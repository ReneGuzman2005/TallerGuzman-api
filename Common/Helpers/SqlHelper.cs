using Microsoft.Data.SqlClient;

using asiastencias_api.DataBase;


namespace asiastencias_api.Common.Helpers
{
	public static class SqlHelper
	{
		public static int ExecuteNonQuery(string query, Dictionary<string, object> parameters)
		{
			using (var connection = new SqlConnection(ConnectionStrings.GetConnectionString()))
			{
				connection.Open();
				using (var command = new SqlCommand(query, connection))
				{
					if (parameters != null)
					{
						foreach (var param in parameters)
						{
							// Si el valor es null, se manda DBNull.Value
							command.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
						}
					}
					return command.ExecuteNonQuery();
				}
			}
		}
	}
}
