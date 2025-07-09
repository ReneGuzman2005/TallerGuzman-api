using asiastencias_api.Src.Module.Accounts.Domain.Interfaces;


namespace asiastencias_api.Src.Module.Accounts.Domain.Models
{
	public class ReadAccountModel : IReadAcccountsResultInterface
	{
		public int? id { get; set; }
		public string? fullName { get; set; }
		public string? email { get; set; }
		public string? username { get; set; }
		public string? passwordHash { get; set; }
		public bool? isActive { get; set; }
		public string? phonePrefix { get; set; }
		public string? phone { get; set; }
		public DateTime? createdAt { get; set; }
		public int? idAppRole { get; set; }
		public int? idAppGender { get; set; }
	}
}
