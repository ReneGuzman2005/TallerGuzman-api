using asiastencias_api.Src.Module.Accounts.Domain.Interfaces;

namespace asiastencias_api.Src.Module.Accounts.Domain.Models
{
	public class CreateAccessTokenModel : ICreateAccessTokenInterface
	{
		public string? username { get; set; }
		public int? idAccount { get; set; }
		public int? idAppRole { get; set; }
	}

	public class CreateAccessTokenResultModel : ICreateAccessTokenResultInterface
	{
		public bool success { get; set; }
		public string access_token { get; set; }
	}
}
