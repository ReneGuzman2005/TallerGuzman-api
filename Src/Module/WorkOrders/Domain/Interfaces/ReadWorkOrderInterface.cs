
namespace asiastencias_api.Src.Module.WorkOrder.Domain.Interfaces
{
	public interface IReadWorkOrderInterface
	{
		int id { get; set; }
		string? owner { get; set; }
		string plates { get; set; }
		DateTime? closureDate { get; set; }
		DateTime createdAt { get; set; }
		int status { get; set; }
		decimal? totalAmount { get; set; }
	}
}
