using asiastencias_api.Src.Module.Employment.Domain.Interfaces;

namespace asiastencias_api.Src.Module.Employment.Domain.Models
{
	public class CreateEmploymentModel : ICreateEmploymentInterface
	{
		public int idAccount { get; set; }
	}

	public class CreateEmploymentResultModel : ICreateEmploymentResultInterface
	{
		public bool success { get; set; }
		public int? id { get; set; }
	}
}
