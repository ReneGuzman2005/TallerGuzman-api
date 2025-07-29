namespace asiastencias_api.Src.Module.WorkOrder.Domain.Interfaces
{
	public interface IFilterWorkOrdersInterface
	{
		string? plates { get; set; }
		string? owner { get; set; }
		string? employmentName { get; set; }
		DateTime? createdAt { get; set; }
	}
	public interface IFilterWorkOrdersResultInterface
	{
		int id { get; set; }
		string? employmentName { get; set; }
		int status { get; set; }
		string plates { get; set; }
		string? owner { get; set; }
		DateTime? closureDate { get; set; }
		DateTime createdAt { get; set; }
		DateTime updatedAt { get; set; }
		DateTime? deletedAt { get; set; }
		decimal? amountTotal { get; set; }

	}
}