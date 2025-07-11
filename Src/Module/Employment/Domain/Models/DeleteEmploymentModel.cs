using asiastencias_api.Src.Module.Employment.Domain.Interfaces;

namespace asiastencias_api.Src.Module.Employment.Domain.Models
{
	public class DeleteEmploymentModel : IDeleteEmploymentInterface
	{
		public int id { get; set; }
	}
}
