using asiastencias_api.Src.Module.WorkOrder.Domain.Interfaces;


public class FilterWorkOrdersModel : IFilterWorkOrdersInterface
{
	public string? plates { get; set; }
	public string? owner { get; set; }
	public string? employmentName { get; set; }
	public DateTime? createdAt { get; set; }
}

public class FilterWorkOrdersResultModel : IFilterWorkOrdersResultInterface
{
	public int id { get; set; }
	public string? employmentName { get; set; }
	public int status { get; set; }
	public string plates { get; set; }
	public string? owner { get; set; }
	public DateTime? closureDate { get; set; }
	public DateTime createdAt { get; set; }
	public DateTime updatedAt { get; set; }
	public DateTime? deletedAt { get; set; }
	public string? description { get; set; }
	public decimal? amountTotal { get; set; }
}