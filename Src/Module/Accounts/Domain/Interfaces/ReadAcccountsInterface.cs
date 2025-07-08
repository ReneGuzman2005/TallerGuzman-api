namespace asiastencias_api.Src.Module.Accounts.Domain.Interfaces
{
	public interface IReadAcccountsResultInterface
	{
		int? id { get; set; }
		string? fullName { get; set; }
		string? email { get; set; }
		string? username { get; set; }
		string? passwordHash { get; set; }
		Boolean? isActive { get; set; }
		int? phonePrefix { get; set; }
		int? phone { get; set; }
		DateTime? cratedAt { get; set; }
		int? idAppRole { get; set; }
		int? idAppGender { get; set; }
	}
}
