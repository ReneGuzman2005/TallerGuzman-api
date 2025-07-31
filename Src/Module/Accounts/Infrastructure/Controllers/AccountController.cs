
using asiastencias_api.Src.Module.Accounts.Application;
using asiastencias_api.Src.Module.Accounts.Domain.Models;
using asiastencias_api.Src.Module.Accounts.Infrastructure.Dtos;


namespace asiastencias_api.Src.Module.Accounts.Infrastructure.Controllers
{
	[ApiController]
	[Route("v1/account")]
	public class AccountController : ControllerBase
	{

		private readonly CreateAccountApplication createAccountApplication;
		private readonly CheckEmploymentIsverifiedApplication checkEmploymentIsverifiedApplication;
		private readonly ReadAccountsApplication readAccountsApplication;
		private readonly UpdateAccountApplication updateAccountApplication;
		private readonly DeleteAccountApplication deleteAccountApplication;
		private readonly DeleteAccessTokenApplication deleteAccessTokenApplication;
		private readonly LoginApplication loginApplication;


		public AccountController
			(
				CreateAccountApplication _createAccountApp,
				CheckEmploymentIsverifiedApplication _checkEmploymentIsverifiedApplication,
				ReadAccountsApplication _readAccountsApplication,
				UpdateAccountApplication _updateAccountApplication,
				DeleteAccountApplication _deleteAccountApplication,
				DeleteAccessTokenApplication _deleteAccessTokenApplication,
				LoginApplication _loginApplication
			)
		{
			createAccountApplication = _createAccountApp;
			checkEmploymentIsverifiedApplication = _checkEmploymentIsverifiedApplication;
			readAccountsApplication = _readAccountsApplication;
			updateAccountApplication = _updateAccountApplication;
			deleteAccountApplication = _deleteAccountApplication;
			deleteAccessTokenApplication = _deleteAccessTokenApplication;
			loginApplication = _loginApplication;
		}

		[HttpPost]
		public async Task<IActionResult> CreateAccount([FromBody] CreateAccountBodyDto bodyDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var element = new CreateAccountModel
			{
				fullName = bodyDtos.fullName,
				email = bodyDtos.email,
				username = bodyDtos.username,
				password = bodyDtos.password,
				phonePrefix = bodyDtos.phonePrefix,
				phone = bodyDtos.phone,
				idAppRole = bodyDtos.idAppRole,
				idAppGender = bodyDtos.idAppGender
			};

			var result = await createAccountApplication.CreateAccount(element);
			return StatusCode(result.StatusCode, result);
		}

		[HttpPost("login")]
		public async Task<IActionResult> Login([FromBody] LoginDtos bodyDtos)
		{

			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var element = new LogintWithModel
			{
				username = bodyDtos.username,
				password = bodyDtos.password
			};

			var result = await loginApplication.login(element);
			return StatusCode(result.StatusCode, result);

		}

		[HttpGet]
		public async Task<IActionResult> ReadAccounts()
		{
			var result = await readAccountsApplication.readAccount();
			return Ok(result);
		}
		[HttpGet("Isverified/{id}/employment")]
		public async Task<IActionResult> UpdateAccount([FromRoute] checkEmploymentIsverifiedDtos paramDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);
			var element = new CheckEmploymentIsverifiedModel
			{
				id = paramDtos.id,
			};
			var result = await checkEmploymentIsverifiedApplication.checkEmploymentIsverified(element);
			return StatusCode(result.StatusCode, result);
		}
		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateAccount([FromRoute] UpdateAccountParamDtos paramDtos, [FromBody] UpdateAccountBodyDtos bodyDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);
			var element = new UpdateAccountModel
			{
				id = paramDtos.id,
				fullName = bodyDtos.fullName,
				email = bodyDtos.email,
				username = bodyDtos.username,
				password = bodyDtos.password,
				phonePrefix = bodyDtos.phonePrefix,
				phone = bodyDtos.phone
			};
			var result = await updateAccountApplication.updateAccount(element);
			return StatusCode(result.StatusCode, result);
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteAccount([FromRoute] DeleteAccountParamDtos paramDtos, [FromBody] DeleteAccountParamDtos bodyDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);
			var element = new DeleteAccountModel
			{
				id = paramDtos.id
			};
			var result = await deleteAccountApplication.deleteAccount(element);
			return StatusCode(result.StatusCode, result);
		}

		[HttpDelete("token/{id}")]
		public async Task<IActionResult> DeleteAccessToken([FromRoute] DeleteAccessTokenParamsDtos paramDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);
			var element = new DeleteAccessTokenModel
			{
				id = paramDtos.id
			};
			var result = await deleteAccessTokenApplication.deleteAccessToken(element);
			return StatusCode(result.StatusCode, result);
		}
	}
}
