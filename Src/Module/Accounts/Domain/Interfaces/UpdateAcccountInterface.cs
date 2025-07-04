

namespace asiastencias_api.Src.Module.Accounts.Domain.Interfaces
{
	public interface IUpdateAcccountInterface
	{
		int id { get; set; }
		string fullName { get; set; }
		string email { get; set; }
		string username { get; set; }
		string password { get; set; }
		int phonePrefix { get; set; }
		int phone { get; set; }

	}
}
