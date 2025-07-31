namespace asiastencias_api.Src.Module.WorkHours.Domain.Interfaces
{
	public interface IUpdateWorkHoursInterface
	{
		int id { get; set; }
		TimeSpan? endTime { get; set; }
		decimal? totalHours { get; set; }
		decimal? extraHours { get; set; }
	}
}
