using asiastencias_api.Src.Module.WorkOrder.Application;
using asiastencias_api.Src.Module.WorkOrder.Domain.Models;
using asiastencias_api.Src.Module.WorkOrder.Infrastructure.Dtos;


namespace asiastencias_api.Src.Module.WorkOrder.Infrastructure.Controllers
{
	[ApiController]
	[Route("v1/workOrder")]
	public class WorkOrderController : ControllerBase
	{
		private readonly CreateWorkOrderApplication createWorkOrderApplication;
		private readonly ReadWorkOrderApplication readWorkOrderApplication;
		private readonly FilterWorkOrderApplication filterWorkOrderApplication;
		private readonly UpdateWorkOrderApplication updateWorkOrderApplication;
		private readonly DeleteWorkOrderApplication deleteWorkOrderApplication;

		public WorkOrderController
			(
				CreateWorkOrderApplication _createWorkOrderApp,
				ReadWorkOrderApplication _readWorkOrderApp,
				FilterWorkOrderApplication _filterWorkOrdersApp,
				UpdateWorkOrderApplication _updateWorkOrderApp,
				DeleteWorkOrderApplication _deleteWorkOrderApp
			)
		{
			createWorkOrderApplication = _createWorkOrderApp;
			readWorkOrderApplication = _readWorkOrderApp;
			filterWorkOrderApplication = _filterWorkOrdersApp;
			updateWorkOrderApplication = _updateWorkOrderApp;
			deleteWorkOrderApplication = _deleteWorkOrderApp;
		}

		[HttpPost]
		public async Task<IActionResult> createWorkOrder([FromForm] CreateWorkOrderDtos bodyDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var element = new CreateWorkOrderModel
			{
				status = bodyDtos.status,
				idEmployment = bodyDtos.idEmployment,
				idVehicleInformation = bodyDtos.idVehicleInformation,
				filePdf = bodyDtos.filePdf
			};

			var result = await createWorkOrderApplication.createWorkOrder(element);
			return StatusCode(result.StatusCode, result);
		}

		[HttpGet]
		public async Task<IActionResult> readWorkOrder()
		{
			var result = await readWorkOrderApplication.readWorkOrder();
			return Ok(result);
		}

		[HttpGet("filter")]
		public async Task<IActionResult> GetFilteredWorkOrders([FromQuery] FilterWorkOrderParamsDtos paramsDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);


			var element = new FilterWorkOrdersModel
			{
				plates = paramsDtos.plates,
				owner = paramsDtos.owner,
				employmentName = paramsDtos.employmentName,
				createdAt = paramsDtos.createdAt
			};

			var result = await filterWorkOrderApplication.filterWorkOrder(element);

			return StatusCode(result.StatusCode, result);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> updateWorkOrder([FromRoute] UpdateWorkOrderParamsDtos paramDtos, [FromBody] UpdateWorkOrderBodyDtos bodyDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var element = new UpdateWorkOrderModel
			{
				id = paramDtos.id,
				status = bodyDtos.status,
				closureDate = bodyDtos.closureDate,
				idEmployment = bodyDtos.idEmployment,
				idVehicleInformation = bodyDtos.idVehicleInformation
			};

			var result = await updateWorkOrderApplication.updateWorkOrder(element);
			return StatusCode(result.StatusCode, result);
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> deleteWorkOrder([FromRoute] DeleteWorkOrderDtos paramDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var element = new DeleteWorkOrderModel
			{
				id = paramDtos.id,
			};

			var result = await deleteWorkOrderApplication.deleteWorkOrder(element);
			return StatusCode(result.StatusCode, result);
		}
	}
}