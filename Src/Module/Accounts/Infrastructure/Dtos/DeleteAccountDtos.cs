using asiastencias_api.Src.Module.Accounts.Domain.Models;


namespace asiastencias_api.Src.Module.Accounts.Infrastructure.Dtos
{
	public class DeleteAccountParamDtos : DeleteAccountModel
	{
		[Required]
		[IdValidator]
		public int Id { get; set; }

	}

	public class DeleteAccountBodyDtos : DeleteAccountModel
	{
		[Required]
		[StringValidator(8, 100)]
		string password { get; set; }

		[Required]
		[StringValidator(3, 100)]
		public string username { get; set; }

	}

}
