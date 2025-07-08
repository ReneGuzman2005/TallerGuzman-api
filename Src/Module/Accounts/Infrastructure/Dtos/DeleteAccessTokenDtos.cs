using asiastencias_api.Src.Module.Accounts.Domain.Models;


namespace asiastencias_api.Src.Module.Accounts.Infrastructure.Dtos
{
	public class DeleteAccessTokenParamsDtos : DeleteAccessTokenModel
	{
		[Required]
		[IdValidator]
		public int Id { get; set; }
	}
}
