namespace asiastencias_api.Src.Module.WorkHours.Infrastructure.Dtos
{
	public class FilterWorkHoursParamsDtos
	{
		[DateValidator("dd/MM/yyyy")]
		public DateTime? day { get; set; }

		[Range(1, 53)]
		public int? week { get; set; }

		[Range(1, 2)]
		public int? fortnight { get; set; }

		[Range(1, 12)]
		public int? month { get; set; }

		[Range(2000, 2100)]
		public int? year { get; set; }
	}
}
