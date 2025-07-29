using asiastencias_api.Src.Module.WorkOrderDescription.Domain.Interfaces;
using System;

namespace asiastencias_api.Src.Module.WorkOrderDescription.Domain.Models
{
	public class ReadWorkOrderDescriptionModel : IReadWorkOrderDescriptionInterface
	{
		public int idWorkOrder { get; set; }
	}

	public class ReadWorkOrderDescriptionResultModel : IReadWorkOrderDescriptionResultInterface
	{
		public int id { get; set; }
		public string description { get; set; }
		public float amount { get; set; }
		public int idWorkOrder { get; set; }
	}
}