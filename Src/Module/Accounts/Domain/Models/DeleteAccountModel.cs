using asiastencias_api.Src.Module.Accounts.Domain.Interfaces;


namespace asiastencias_api.Src.Module.Accounts.Domain.Models
{
	public class DeleteAccountModel : IDeleteAcccountInterface
	{
		public int? id { get; set; }
		public string username { get; set; }
		public string password { get; set; }
	}
}
