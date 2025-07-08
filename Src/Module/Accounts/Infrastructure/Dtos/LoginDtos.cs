namespace asiastencias_api.Src.Module.Accounts.Infrastructure.Dtos
{
	public class LoginDtos : LogintWithModel
	{
		[Required]
		[StringValidator(5, 100)]
		public string username { get; set; }

		[Required]
		[StringValidator(8, 20)]
		public string password { get; set; }
	}
}
