namespace asiastencias_api.Src.Module.Accounts.Infrastructure.Dtos
{
	public class checkEmploymentIsverifiedDtos
	{
		[Required]
		[IdValidator]
		public int id { get; set; }
	}
}
