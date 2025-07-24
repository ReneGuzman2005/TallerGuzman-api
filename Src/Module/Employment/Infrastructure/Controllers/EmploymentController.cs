using asiastencias_api.Src.Module.Employment.Application;

using asiastencias_api.Src.Module.Employment.Domain.Models;

using asiastencias_api.Src.Module.Employment.Infrastructure.Dtos;


namespace asiastencias_api.Src.Module.Employment.Infrastructure.Controllers
{
	[ApiController]
	[Route("v1/employment")]
	public class EmploymentController : ControllerBase
	{

		private readonly CreateEmploymentApplication createEmploymentApplication;
		private readonly ReadEmploymentApplication readEmploymentApplication;
		private readonly ReadAllEmploymentApplication readAllEmploymentApplication;
		private readonly DeleteEmploymentApplication deleteEmploymentApplication;

		public EmploymentController(

			CreateEmploymentApplication _createEmploymentApplication,
			ReadEmploymentApplication _readEmploymentApplication,
			ReadAllEmploymentApplication _readAllEmploymentApplication,
			DeleteEmploymentApplication _deleteEmploymentApplication

			)
		{
			createEmploymentApplication = _createEmploymentApplication;
			readEmploymentApplication = _readEmploymentApplication;
			readAllEmploymentApplication = _readAllEmploymentApplication;
			deleteEmploymentApplication = _deleteEmploymentApplication;
		}

		[HttpPost]
		public async Task<IActionResult> createEmployment([FromBody] CreateEmploymentDtos bodyDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var element = new CreateEmploymentModel
			{
				idAccount = bodyDtos.idAccount
			};

			var result = await createEmploymentApplication.createEmployment(element);
			return StatusCode(result.StatusCode, result);
		}
		[HttpGet]
		public async Task<IActionResult> readAllEmployment()
		{
			var result = await readAllEmploymentApplication.readAllEmployment();
			return StatusCode(result.StatusCode, result);
		}
		[HttpGet("{idAccount}")]
		public async Task<IActionResult> readEmployment([FromRoute] ReadEmploymentParamsDtos paramsDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var element = new ReadEmploymentModel
			{
				idAccount = paramsDtos.idAccount,
			};
			var result = await readEmploymentApplication.readEmployment(element);
			return StatusCode(result.StatusCode, result);
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> deleteEmployment([FromRoute] DeleteEmploymentDtos paramsDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var element = new DeleteEmploymentDtos { id = paramsDtos.id, };

			var result = await deleteEmploymentApplication.deleteEmployment(element);
			return StatusCode(result.StatusCode, result);
		}
	}
}
