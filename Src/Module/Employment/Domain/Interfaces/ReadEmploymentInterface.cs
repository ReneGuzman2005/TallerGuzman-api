namespace asiastencias_api.Src.Module.Employment.Domain.Interfaces
{
	public interface IReadEmploymentInterface
	{
		int idAccount { get; set; }
	}

	public interface IReadEmploymentResultInterface
	{
		int id { get; set; }
		string fullName { get; set; }
		string email { get; set; }
		string phone_prefix { get; set; }
		string phone { get; set; }
		bool isVerified { get; set; }
	}
}
