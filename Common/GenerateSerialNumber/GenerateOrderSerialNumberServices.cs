namespace asiastencias_api.Common.GenerateSerialNumber
{
	public class GenerateSerialNumberServices
	{
		public static string CreateSerialNumber(String date, string id)
		{
			string year = DateTime.UtcNow.Year.ToString();
			string prefix = $"ORD-{year}-";
			string paddedId = int.Parse(id).ToString("D5");
			string serial = $"ORD-{year}-{paddedId}";
			return serial;

		}
	}
}
