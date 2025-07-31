namespace asiastencias_api.Src.Module.WorkHours.Domain.Interfaces
{
	public interface IWorkHoursCalculatorInterface
	{
		int id { get; set; }
	}
	public interface IWorkHoursCalculatorResultInterface
	{
		TimeSpan startTime { get; set; }
		decimal standardDailyHours { get; set; }
	}
}
