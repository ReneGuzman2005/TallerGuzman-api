using asiastencias_api.Src.Module.WorkHours.Domain.Interfaces;

namespace asiastencias_api.Src.Module.WorkHours.Domain.Models
{
	public class UpdateWorkHoursModel : IUpdateWorkHoursInterface
	{
		public int id { get; set; }
		public TimeSpan? endTime { get; set; }
		public int totalHours { get; set; }
		public int extraHours { get; set; }
	}
}
