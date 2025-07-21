using asiastencias_api.Src.Module.Employment.Domain.Interfaces;

namespace asiastencias_api.Src.Module.Employment.Domain.Models
{
	public class ReadEmploymentModel : IReadEmploymentInterface
	{
		public int idAccount { get; set; }
	}

	public class ReadEmploymentResultModel : IReadEmploymentResultInterface
	{
		public int id { get; set; }
		public string fullName { get; set; }
		public string email { get; set; }
		public string phone_prefix { get; set; }
		public string phone { get; set; }
		public bool isVerified { get; set; }
	}
}
