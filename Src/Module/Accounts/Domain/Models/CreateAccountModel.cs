using asiastencias_api.Src.Module.Accounts.Domain.Interfaces;


namespace asiastencias_api.Src.Module.Accounts.Domain.Models
{
	public class CreateAccountModel : ICreateAcccountInterface
	{
		public string fullName { get; set; }
		public string email { get; set; }
		public string username { get; set; }
		public string password { get; set; }
		public int phonePrefix { get; set; }
		public int phone { get; set; }
		public int idAppRole { get; set; }
		public int idAppGender { get; set; }
	}

	public class CreateAccountResultModel : ICreateAccountResultInterface
	{
		public Boolean success { get; set; }
		public int? id { get; set; }
	}
}
