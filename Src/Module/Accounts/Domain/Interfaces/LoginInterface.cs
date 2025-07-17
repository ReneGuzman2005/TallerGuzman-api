namespace asiastencias_api.Src.Module.Accounts.Domain.Interfaces
{
	public interface ILoginInterface
	{
		string username { get; set; }
		string password { get; set; }
	}

	public interface ILoginResultInterface
	{
		bool success { get; set; }
		int? idAccount { get; set; }
		string username { get; set; }
		string passwordHash { get; set; }
		bool isActive { get; set; }
		int? idAppRole { get; set; }
		public string? accessToken { get; set; }
	}
}
