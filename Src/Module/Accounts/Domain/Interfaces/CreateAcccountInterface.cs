namespace asiastencias_api.Src.Module.Accounts.Domain.Interfaces
{
	public interface ICreateAcccountInterface
	{
		string fullName { get; set; }
		string email { get; set; }
		string username { get; set; }
		string password { get; set; }
		int phonePrefix { get; set; }
		int phone { get; set; }
		int idAppRole { get; set; }
		int idAppGender { get; set; }
	}

	public interface ICreateAccountResultInterface
	{
		Boolean success { get; set; }
		int? id { get; set; }
	}
}
