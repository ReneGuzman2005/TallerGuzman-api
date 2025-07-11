namespace asiastencias_api.Src.Module.Employment.Domain.Interfaces
{
	public interface ICreateEmploymentInterface
	{
		int idAccount { get; set; }
	}

	public interface ICreateEmploymentResultInterface
	{
		bool success { get; set; }
		int? id { get; set; }
	}
}