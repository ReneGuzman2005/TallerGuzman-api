using asiastencias_api.Src.Module.Accounts.Domain.Models;


namespace asiastencias_api.Src.Module.Accounts.Infrastructure.Dtos
{
	public class CreateAccountBodyDto : CreateAccountModel
	{
		[Required]
		[StringValidator(3, 100)]
		public string fullName { get; set; }

		[Required]
		[EmailAddress]
		public string email { get; set; }

		[Required]
		[StringValidator(5, 100)]
		public string username { get; set; }

		[Required]
		[StringValidator(8, 20)]
		public string password { get; set; }

		[Required]
		public int phonePrefix { get; set; }

		[Required]
		[PhoneValidator]
		public string phone { get; set; }

		[IdValidator]
		public int idAppRole { get; set; }

		[IdValidator]
		public int idAppGender { get; set; }
	}
}
