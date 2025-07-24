
namespace asiastencias_api.Src.Module.WorkOrder.Domain.Interfaces
{
	public interface IReadWorkOrderInterface
	{
		int id { get; set; }
		string? owner { get; set; }
		string plates { get; set; }
		string? closureDate { get; set; }
		string? createdAt { get; set; }
		int status { get; set; }
		decimal? totalAmount { get; set; }
	}
}
