

namespace asiastencias_api.Src.Module.Accounts.Domain.Interfaces
{
	public interface IDeleteAcccountInterface
	{
		int? id { get; set; }
		string username { get; set; }
		string password { get; set; }
	}

}
