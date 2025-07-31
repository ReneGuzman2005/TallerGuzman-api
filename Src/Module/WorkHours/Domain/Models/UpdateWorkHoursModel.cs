using asiastencias_api.Src.Module.WorkHours.Domain.Interfaces;

namespace asiastencias_api.Src.Module.WorkHours.Domain.Models
{
	public class UpdateWorkHoursModel : IUpdateWorkHoursInterface
	{
		public int id { get; set; }
		public TimeSpan? endTime { get; set; }
		public decimal? totalHours { get; set; }
		public decimal? extraHours { get; set; }
	}
}
