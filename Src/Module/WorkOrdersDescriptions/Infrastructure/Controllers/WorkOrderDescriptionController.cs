using asiastencias_api.Src.Module.WorkOrderDescription.Application;
using asiastencias_api.Src.Module.WorkOrderDescription.Domain.Interfaces;
using asiastencias_api.Src.Module.WorkOrderDescription.Domain.Models;
using asiastencias_api.Src.Module.WorkOrdersDescriptions.Infrastructure.Dtos;

namespace asiastencias_api.Src.Module.WorkOrdersDescriptions.Infrastructure.Controllers
{
	[ApiController]
	[Route("v1/workOrderDescriptions")]
	public class WorkOrderDescriptionController : ControllerBase
	{
		private readonly CreateWorkOrderDescriptionApplication createWorkOrderDescriptionApplication;
		private readonly ReadWorkOrderDescriptionApplication readWorkOrderDescriptionApplication;
		private readonly UpdateWorkOrderDescriptionApplication updateWorkOrderDescriptionApplication;
		private readonly DeleteWorkOrderDescriptionApplication deleteWorkOrderDescriptionApplication;
		private readonly DeleteWorkOrderDescriptionByWorkOrderApplication deleteWorkOrderDescriptionByWorkOrderApplication;

		public WorkOrderDescriptionController
			(
				CreateWorkOrderDescriptionApplication _createWorkOrderDescriptionApp,
				ReadWorkOrderDescriptionApplication _readWorkOrderDescriptionApp,
				UpdateWorkOrderDescriptionApplication _updateWorkOrderDescriptionApp,
				DeleteWorkOrderDescriptionApplication _deleteWorkOrderDescriptionApp,
				DeleteWorkOrderDescriptionByWorkOrderApplication _deleteWorkOrderDescriptionByWorkOrderApp
			)
		{
			createWorkOrderDescriptionApplication = _createWorkOrderDescriptionApp;
			readWorkOrderDescriptionApplication = _readWorkOrderDescriptionApp;
			updateWorkOrderDescriptionApplication = _updateWorkOrderDescriptionApp;
			deleteWorkOrderDescriptionApplication = _deleteWorkOrderDescriptionApp;
			deleteWorkOrderDescriptionByWorkOrderApplication = _deleteWorkOrderDescriptionByWorkOrderApp;
		}

		[HttpPost]
		public async Task<IActionResult> createWorkOrderDescriptions([FromBody] List<CreateWorkOrderDescriptionBodyDtos> bodyDtos)
		{
			if (!ModelState.IsValid || bodyDtos == null || bodyDtos.Count == 0)
				return BadRequest(ModelState);

			var elements = bodyDtos.Select(dto => new CreateWorkOrderDescriptionModel
			{
				description = dto.description,
				amount = dto.amount,
				idWorkOrder = dto.idWorkOrder
			}).ToList<ICreateWorkOrderDescriptionInterface>();

			var result = await createWorkOrderDescriptionApplication.createWorkOrderDescriptions(elements);
			return StatusCode(result.StatusCode, result);
		}


		[HttpGet("{idWorkOrder}")]
		public async Task<IActionResult> readWorkOrderDescriptions([FromRoute] ReadWorkOrderDescriptionParamsDtos paramDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var element = new ReadWorkOrderDescriptionModel
			{
				idWorkOrder = paramDtos.idWorkOrder
			};

			var result = await readWorkOrderDescriptionApplication.readWorkOrderDescriptions(element);
			return StatusCode(result.StatusCode, result);
		}

		[HttpPut("{idWorkOrder}")]
		public async Task<IActionResult> updateWorkOrderDescription([FromRoute] UpdateWorkOrderDescriptionParamsDtos paramDtos, [FromBody] List<UpdateWorkOrderDescriptionBodyDtos> bodyDtos)
		{
			if (!ModelState.IsValid || bodyDtos == null)
				return BadRequest(ModelState);

			var element = bodyDtos.Select(dto => new UpdateWorkOrderDescriptionModel
			{
				id = dto.id,
				description = dto.description,
				amount = dto.amount,
				idWorkOrder = paramDtos.idWorkOrder
			}).ToList<IUpdateWorkOrderDescriptionInterface>();

			var result = await updateWorkOrderDescriptionApplication.updateWorkOrderDescriptions(element);
			return StatusCode(result.StatusCode, result);
		}
		[HttpDelete("{id}")]
		public async Task<IActionResult> deleteWorkOrderDescription([FromRoute] DeleteWorkOrderDescriptionParamsDtos paramDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var element = new DeleteWorkOrderDescriptionModel
			{
				id = paramDtos.id
			};

			var result = await deleteWorkOrderDescriptionApplication.deleteWorkOrderDescriptions(element);
			return StatusCode(result.StatusCode, result);
		}

		[HttpDelete("byWorkOrder/{idWorkOrder}")]
		public async Task<IActionResult> deleteWorkOrderDescriptionsByWorkOrder([FromRoute] DeleteWorkOrderDescriptionByWorkOrderParamasDtos paramDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var element = new DeleteWorkOrderDescriptionByWorkOrderModel
			{
				idWorkOrder = paramDtos.idWorkOrder
			};

			var result = await deleteWorkOrderDescriptionByWorkOrderApplication.deleteWorkOrderDescriptionsByWorkOrder(element);
			return StatusCode(result.StatusCode, result);
		}
	}
}
