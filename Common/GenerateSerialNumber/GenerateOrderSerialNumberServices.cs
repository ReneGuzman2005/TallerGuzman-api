namespace asiastencias_api.Common.GenerateSerialNumber
{
	public class GenerateSerialNumberServices
	{
		public static string CreateSerialNumber(int id)
		{
			int incrementId = id + 1;
			string fecha = DateTime.UtcNow.ToString("MM-yyyy"); // Ejemplo: "07-2025"
			string paddedId = incrementId.ToString("D4");
			string serial = $"ORD-{fecha}-{paddedId}";
			return serial;
		}
	}
}
