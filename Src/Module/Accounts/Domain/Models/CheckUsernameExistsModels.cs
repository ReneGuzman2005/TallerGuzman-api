using asiastencias_api.Src.Module.Accounts.Domain.Interfaces;


namespace asiastencias_api.Src.Module.Accounts.Domain.Models
{
	public class CheckUsernameExistsModels : ICheckUsernameExists
	{
		public string username { get; set; }
	}
}
