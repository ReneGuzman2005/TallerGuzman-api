using asiastencias_api.Src.Module.EmploymentSalary.Application;
using asiastencias_api.Src.Module.EmploymentSalary.Domain.models;
using asiastencias_api.Src.Module.EmploymentSalary.Infrastructure.Dtos;

namespace asiastencias_api.Src.Module.EmploymentSalary.Infrastructure.Controllers
{
	[ApiController]
	[Route("v1/employmentSalary")]
	public class EmploymentSalaryController : ControllerBase
	{
		private readonly CreateEmploymentSalaryApplication createEmploymentSalaryApplication;
		private readonly ReadEmploymentsSalaryApplication readEmploymentsSalaryApplication;
		private readonly UpdateEmploymentSalaryApplication updateEmploymentSalaryApplication;
		private readonly UpdateNewEmploymentSalaryApplication updateNewEmploymentSalaryApplication;
		private readonly DeleteEmploymentSalaryApplication deleteEmploymentSalaryApplication;

		public EmploymentSalaryController
			(
				CreateEmploymentSalaryApplication _createEmploymentSalaryApp,
				ReadEmploymentsSalaryApplication _readEmploymentsSalaryApp,
				UpdateEmploymentSalaryApplication _updateEmploymentSalaryApp,
				UpdateNewEmploymentSalaryApplication _updateNewEmploymentSalaryApp,
				DeleteEmploymentSalaryApplication _deleteEmploymentSalaryApp
			)
		{
			createEmploymentSalaryApplication = _createEmploymentSalaryApp;
			readEmploymentsSalaryApplication = _readEmploymentsSalaryApp;
			updateEmploymentSalaryApplication = _updateEmploymentSalaryApp;
			updateNewEmploymentSalaryApplication = _updateNewEmploymentSalaryApp;
			deleteEmploymentSalaryApplication = _deleteEmploymentSalaryApp;
		}

		[HttpPost]
		public async Task<IActionResult> createEmploymentSalary([FromBody] CreateEmploymentSalaryDtos bodyDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var element = new CreateEmploymentSalaryModel
			{
				idEmployment = bodyDtos.idEmployment,
				salaryMonth = bodyDtos.salaryMonth,
				salaryHours = bodyDtos.salaryHours,
				salaryExtraHours = bodyDtos.salaryExtraHours,
				standardDailyHours = bodyDtos.standardDailyHours
			};

			var result = await createEmploymentSalaryApplication.createEmploymentSalary(element);
			return StatusCode(result.StatusCode, result);
		}

		[HttpGet]
		public async Task<IActionResult> readEmploymentSalary()
		{
			var result = await readEmploymentsSalaryApplication.readEmploymentSalary();
			return Ok(result);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> updateEmploymentSalary([FromRoute] UpdateEmploymentSalaryParamsDtos paramDtos, [FromBody] UpdateEmploymentSalaryBodyDtos bodyDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);
			var element = new UpdateEmploymentSalaryModel
			{
				id = paramDtos.id,
				salaryMonth = bodyDtos.salaryMonth,
				salaryHours = bodyDtos.salaryHours,
				salaryExtraHours = bodyDtos.salaryExtraHours,
				standardDailyHours = bodyDtos.standardDailyHours
			};
			var result = await updateEmploymentSalaryApplication.updateEmploymentSalary(element);
			return StatusCode(result.StatusCode, result);
		}

		[HttpPut("new/{id}")]
		public async Task<IActionResult> updateNewEmploymentSalary([FromRoute] UpdateNewEmploymentSalaryParamsDtos paramDtos, [FromBody] UpdateNewEmploymentSalaryBodyDtos bodyDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);
			var element = new UpdateNewEmploymentSalaryModel
			{
				id = paramDtos.id,
				idEmployment = bodyDtos.idEmployment,
				salaryMonth = bodyDtos.salaryMonth,
				salaryHours = bodyDtos.salaryExtraHours,
				salaryExtraHours = bodyDtos.salaryExtraHours
			};
			var result = await updateNewEmploymentSalaryApplication.updateNewEmploymentSalary(element);
			return StatusCode(result.StatusCode, result);
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> deleteEmploymentSalary([FromRoute] DeleteEmploymentSalaryParamsDtos paramDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);
			var element = new DeleteEmploymentSalaryModel
			{
				id = paramDtos.id,
			};
			var result = await deleteEmploymentSalaryApplication.deleteEmploymentSalary(element);
			return StatusCode(result.StatusCode, result);
		}
	}
}
