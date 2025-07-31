namespace asiastencias_api.Common.WorkHoursCalculator
{
	public static class WorkHoursCalculator
	{
		public static decimal CalculateTotalHours(TimeSpan startTime, TimeSpan endTime)
			=> (decimal)(endTime - startTime).TotalHours;
		public static decimal CalculateExtraHours(decimal totalHours, decimal standardDailyHours)
			=> Math.Max(0, totalHours - standardDailyHours);
	}
}
