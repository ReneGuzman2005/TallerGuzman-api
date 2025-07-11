using asiastencias_api.Src.Module.Employment.Domain.Models;

namespace asiastencias_api.Src.Module.Employment.Infrastructure.Dtos
{
	public class DeleteEmploymentDtos : DeleteEmploymentModel
	{
		[Required]
		[IdValidator]
		public int id { get; set; }
	}
}
