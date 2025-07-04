using asiastencias_api.Src.Module.Accounts.Domain.Interfaces;


namespace asiastencias_api.Src.Module.Accounts.Domain.Models
{
	public class UpdateAccountModel : IUpdateAcccountInterface
	{
		public int id { get; set; }
		public string fullName { get; set; }
		public string email { get; set; }
		public string username { get; set; }
		public string password { get; set; }
		public int phonePrefix { get; set; }
		public int phone { get; set; }
	}
}
