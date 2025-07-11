using asiastencias_api.Src.Module.Employment.Domain.Models;

namespace asiastencias_api.Src.Module.Employment.Infrastructure.Dtos
{
	public class ReadEmploymentDtos : ReadEmploymentModel
	{
		[Required]
		[IdValidator]
		public int idAccount { get; set; }
	}
}
