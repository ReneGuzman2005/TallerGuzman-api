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
		string? phonePrefix { get; set; }
		string? phone { get; set; }
		DateTime? createdAt { get; set; }
		int? idAppRole { get; set; }
		int? idAppGender { get; set; }
	}
}
