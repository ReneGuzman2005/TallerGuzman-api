using asiastencias_api.Src.Module.WorkOrder.Domain.Interfaces;
public class ReadWorkOrderModel : IReadWorkOrderInterface
{
	public int id { get; set; }
	public string? owner { get; set; }
	public DateTime? closureDate { get; set; }
	public DateTime createdAt { get; set; }
	public int status { get; set; }
	public decimal? totalAmount { get; set; }
	public string plates { get; set; }
}