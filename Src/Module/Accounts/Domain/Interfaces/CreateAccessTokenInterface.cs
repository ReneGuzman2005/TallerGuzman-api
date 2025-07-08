namespace asiastencias_api.Src.Module.Accounts.Domain.Interfaces
{
	public interface ICreateAccessTokenInterface
	{
		string? username { get; set; }
		int? idAccount { get; set; }
		int? idAppRole { get; set; }
	}

	public interface ICreateAccessTokenResultInterface
	{
		bool success { get; set; }
		string? access_token { get; set; }
	}
}

