namespace asiastencias_api.Common.GenerateSerialNumber
{
	public class GenerateSerialNumberServices
	{
		public static string CreateSerialNumber(int id)
		{
			string fecha = DateTime.UtcNow.ToString("MM-yyyy"); // Ejemplo: "07-2025"
			string paddedId = (id + 1).ToString("D4");
			string serial = $"ORD-{fecha}-{paddedId}";
			return serial;
		}
	}
}
