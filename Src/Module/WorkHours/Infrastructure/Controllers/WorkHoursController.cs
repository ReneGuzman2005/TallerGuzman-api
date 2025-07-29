using asiastencias_api.Src.Module.WorkHours.Application;
using asiastencias_api.Src.Module.WorkHours.Domain.Models;
using asiastencias_api.Src.Module.WorkHours.Infrastructure.Dtos;

namespace asiastencias_api.Src.Module.WorkHours.Infrastructure.Controllers
{
	[ApiController]
	[Route("v1/workHours")]
	public class WorkHoursController : ControllerBase
	{
		private readonly CreateWorkHoursApplication createWorkHoursApplication;
		private readonly FilterWorkHoursApplication filterWorkHoursApplication;
		private readonly ReadWorkHoursByEmploymentDayApplication readWorkHoursByEmploymentDayApplication;
		private readonly UpdateWorkHoursApplication updateWorkHoursApplication;
		public WorkHoursController(
			CreateWorkHoursApplication _createWorkHoursApplication,
			FilterWorkHoursApplication _filterWorkHoursApplication,
			ReadWorkHoursByEmploymentDayApplication _readWorkHoursByEmploymentDayApplication,
			UpdateWorkHoursApplication _updateWorkHoursApplication
			)
		{
			createWorkHoursApplication = _createWorkHoursApplication;
			filterWorkHoursApplication = _filterWorkHoursApplication;
			readWorkHoursByEmploymentDayApplication = _readWorkHoursByEmploymentDayApplication;
			updateWorkHoursApplication = _updateWorkHoursApplication;
		}

		[HttpPost]
		public async Task<IActionResult> createWorkHours([FromBody] CreateWorkHoursBodyDtos bodyDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var element = new CreateWorkHoursModel()
			{
				idEmployment = bodyDtos.idEmployment,
				workDate = bodyDtos.workDate,
				startTime = bodyDtos.startTime
			};

			var result = await createWorkHoursApplication.createWorkHours(element);
			return StatusCode(result.StatusCode, result);
		}

		[HttpGet("filter")]
		public async Task<IActionResult> filterWorkHours([FromQuery] FilterWorkHoursParamsDtos paramsDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var element = new FilterWorkHoursModel()
			{
				day = paramsDtos.day,
				Week = paramsDtos.week,
				month = paramsDtos.month,
				year = paramsDtos.year
			};

			var result = await filterWorkHoursApplication.filterWorkHours(element);
			return StatusCode(result.StatusCode, result);
		}

		[HttpGet]
		public async Task<IActionResult> readWorkHoursByEmploymentDay([FromRoute] ReadWorkHoursByEmploymentDayParamsDtos paramsDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var element = new ReadWorkHoursByEmploymentDayModel()
			{
				idEmployment = paramsDtos.idEmployment,
			};
			var result = await readWorkHoursByEmploymentDayApplication.readWorkHoursByEmploymentDay(element);
			return StatusCode(result.StatusCode, result);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> updateWorkHours([FromRoute] UpdateWorkHoursParamsDtos paramsDtos, [FromBody] UpdateWorkHoursBodyDtos bodyDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var element = new UpdateWorkHoursModel()
			{
				id = paramsDtos.id,
				endTime = bodyDtos.endTime,
				totalHours = bodyDtos.totalHours,
				extraHours = bodyDtos.extraHours
			};
			var result = await updateWorkHoursApplication.updateWorkHours(element);
			return StatusCode(result.StatusCode, result);
		}
	}

}
