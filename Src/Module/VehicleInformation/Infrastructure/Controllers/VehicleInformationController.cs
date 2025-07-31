using asiastencias_api.Src.Module.VehicleInformation.Application;
using asiastencias_api.Src.Module.VehicleInformation.Domain.Models;
using asiastencias_api.Src.Module.VehicleInformation.Infrastructure.Dtos;
using System.Numerics;


namespace asiastencias_api.Src.Module.VehicleInformation.Infrastructure.Controllers
{
	[ApiController]
	[Route("v1/vehicleInformation")]
	public class VehicleInformationController : ControllerBase
	{
		private readonly CreateVehicleInformationApplication createVehicleInformationApplication;
		private readonly ReadVehicleInformationApplication readVehicleInformationApplication;
		private readonly ReadAllVehicleInformationApplication readAllVehicleInformationApplication;
		private readonly UpdateVehicleInformationApplication updateVehicleInformationApplication;
		private readonly DeleteVehicleInformationApplication deleteVehicleInformationApplication;

		public VehicleInformationController
			(
				CreateVehicleInformationApplication _createVehicleInformationApp,
				ReadVehicleInformationApplication _readVehicleInformationApp,
				ReadAllVehicleInformationApplication _readAllVehicleInformationApp,
				UpdateVehicleInformationApplication _updateVehicleInformationApp,
				DeleteVehicleInformationApplication _deleteVehicleInformationApp
			)
		{
			createVehicleInformationApplication = _createVehicleInformationApp;
			readVehicleInformationApplication = _readVehicleInformationApp;
			readAllVehicleInformationApplication = _readAllVehicleInformationApp;
			updateVehicleInformationApplication = _updateVehicleInformationApp;
			deleteVehicleInformationApplication = _deleteVehicleInformationApp;
		}

		[HttpPost]
		public async Task<IActionResult> createVehicleInformation([FromBody] CreateVehicleInformationDtos bodyDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var element = new CreateVehicleInformationModel
			{
				plates = bodyDtos.plates,
				owner = bodyDtos.owner,
				description = bodyDtos.description
			};

			var result = await createVehicleInformationApplication.createVehicleInformation(element);
			return StatusCode(result.StatusCode, result);
		}
		[HttpGet]
		public async Task<IActionResult> readAllVehicleInformation()
		{
			var result = await readAllVehicleInformationApplication.readAllVehicleInformation();
			return Ok(result);
		}

		[HttpGet("{searchTerm}")]
		public async Task<IActionResult> readVehicleInformation([FromRoute] ReadVehicleInformationParamsDtos paramDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var element = new ReadVehicleInformationModel
			{
				searchTerm = paramDtos.searchTerm
			};

			var result = await readVehicleInformationApplication.readVehicleInformation(element);

			if (result.Data == null)
			{
				return StatusCode(result.StatusCode, result);
			}

			return Ok(result);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> updateVehicleInformation([FromRoute] UpdateVehicleInformationParamsDtos paramDtos, [FromBody] UpdateVehicleInformationBodyDtos bodyDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var element = new UpdateVehicleInformationModel
			{
				id = paramDtos.id,
				plates = bodyDtos.plates,
				owner = bodyDtos.owner,
				description = bodyDtos.description
			};

			var result = await updateVehicleInformationApplication.updateVehicleInformation(element);
			return StatusCode(result.StatusCode, result);
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> deleteVehicleInformation([FromRoute] DeleteVehicleInformationDtos paramDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var element = new DeleteVehicleInformationModel
			{
				id = paramDtos.id,
			};

			var result = await deleteVehicleInformationApplication.deleteVehicleInformation(element);
			return StatusCode(result.StatusCode, result);
		}
	}
}