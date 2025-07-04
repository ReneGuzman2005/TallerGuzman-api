using asiastencias_api.Src.Module.Accounts.Domain.Models;


namespace asiastencias_api.Src.Module.Accounts.Infrastructure.Dtos
{

	public class UpdateAccountBodyDtos : UpdateAccountModel
	{
		[StringValidator(3, 100)]
		public string fullName { get; set; }

		[EmailAddress]
		public string email { get; set; }

		[StringValidator(5, 100)]
		public string username { get; set; }

		[StringValidator(8, 20)]
		public string password { get; set; }

		public int phonePrefix { get; set; }

		[PhoneValidator]
		public int phone { get; set; }

	}

	public class UpdateAccountParamDtos : UpdateAccountModel
	{
		[Required]
		[IdValidator]
		public int id { get; set; }
	}

}
