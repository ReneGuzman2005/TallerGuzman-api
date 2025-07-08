using asiastencias_api.Src.Module.Accounts.Domain.Interfaces;

namespace asiastencias_api.Src.Module.Accounts.Domain.Models
{
	public class DeleteAccessTokenModel : IDeleteAccessTokenInterface
	{
		public int id { get; set; }
	}
}
