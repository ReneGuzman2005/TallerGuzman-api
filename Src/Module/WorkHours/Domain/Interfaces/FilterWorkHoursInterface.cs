namespace asiastencias_api.Src.Module.WorkHours.Domain.Interfaces
{
	public interface IFilterWorkHoursInterface
	{
		DateTime? day { get; set; }
		int? Week { get; set; }
		int? fortnight { get; set; }
		int? month { get; set; }
		int? year { get; set; }

	}
	public interface IFilterWorkHoursResultInterface
	{
		int? id { get; set; }
		string totalHours { get; set; }
		string extraHours { get; set; }
		string fullName { get; set; }
		decimal? amountSalary { get; set; }
	}
}
